using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Api._Repositories;
using Api._Services.Interfaces;
using Api.Dtos;
using Api.Helpers.Utilities;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api._Services.Services
{
    public class STBreakDownListService : ISTBreakDownListService
    {
        private readonly IRepositoryAccessor _repository;
        private readonly IWebHostEnvironment _env;
        public STBreakDownListService(IRepositoryAccessor repository, IWebHostEnvironment env)
        {
            _env = env;
            _repository = repository;
        }


        private async Task<List<STBreakdownLists>> GetBreakdownFromPython(string filePath, int subItemID)
        {
            string exePath = Path.Combine(_env.WebRootPath, "Tools", "ExcelProcess.exe");
            var resultList = new List<STBreakdownLists>();

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = exePath,
                Arguments = $"\"{filePath}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                CreateNoWindow = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8
            };

            using (Process process = Process.Start(startInfo))
            {
                string jsonOutput = await process.StandardOutput.ReadToEndAsync();
                process.WaitForExit();

                if (!string.IsNullOrEmpty(jsonOutput))
                {
                    var rawData = JsonSerializer.Deserialize<List<PyBreakdownItem>>(jsonOutput,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (rawData != null)
                    {
                        resultList = rawData.Select(x => new STBreakdownLists
                        {
                            ID = subItemID,
                            SerialNo = x.SerialNo,
                            PartsName = x.PartsName,
                            OperationSeq = x.OperationSeq,
                            OperationDesc = x.OperationDesc,
                            TypeOfMachine = x.TypeOfMachine,
                            SAM = x.SAM
                        }).ToList();
                    }
                }
            }
            return resultList;
        }

        public async Task<OperationResult> InserSTBreakDownList(string year)
        {
            try
            {
                // 1. Lấy tất cả Invoice có SAM > 0 trong năm được chọn
                var allInvoices = await _repository.STAnnualExports
                    .FindAll(x => x.SAM > 0 && x.Year == year && x.Version == null)
                    .GroupBy(x => x.Invoice)
                    .Select(x => x.Key)
                    .OrderBy(x => x)
                    .ToListAsync();

                foreach (var invoice in allInvoices)
                {
                    // 2. Nhóm theo Invoice và StyleCD để xử lý từng cụm Style
                    var styleGroups = await _repository.STAnnualExports
                        .FindAll(x => x.SAM > 0 && x.Invoice == invoice && x.Year == year)
                        .Where(item => item.SAM > 0 && item.Invoice == invoice && item.Year == year)
                        .GroupBy(item => new { item.Invoice, item.StyleCD })
                        .Select(group => new GroupByInvoice
                        {
                            Invoice = group.Key.Invoice,
                            StyleCD = group.Key.StyleCD,
                            SAM = group.Min(item => item.SAM)
                        })
                        .ToListAsync();

                    foreach (var styleItem in styleGroups)
                    {
                        // Lấy danh sách con để map ID và tính toán
                        var subItems = await _repository.STAnnualExports
                            .FindAll(x => x.Invoice == styleItem.Invoice && x.StyleCD == styleItem.StyleCD && x.Year == year)
                            .OrderBy(x => x.SAM)
                            .ToListAsync();

                        foreach (var subItem in subItems)
                        {
                            // 3. Tìm mapping file đã quét từ folder BreakdownSheet
                            var fileMapping = await _repository.STBreakdownSheetFileNames
                                .FirstOrDefaultAsync(x => x.StyleName.Trim() == subItem.StyleName.Trim() && x.Year == year);

                            if (fileMapping != null)
                            {
                                string fullPath = Path.Combine(fileMapping.FolderName, fileMapping.FileName);

                                // 4. Gọi Python EXE lấy danh sách công đoạn (Operations)
                                var breakdownData = await GetBreakdownFromPython(fullPath, subItem.ID);

                                if (breakdownData != null && breakdownData.Any())
                                {
                                    decimal sumSamExcel = breakdownData.Sum(x => x.SAM);

                                    // 5. Logic tính RealSAM
                                    // Công thức: (SAM_Annual * 60) * (SAM_Operation / Sum_SAM_Excel) * LayoutEff
                                    breakdownData.ForEach(x =>
                                    {
                                        x.BreakdownNo = 0;
                                        x.RealSAM = (subItem.SAM * 60) * (x.SAM / sumSamExcel) * (subItem.LayoutBalEff ?? 1);
                                    });

                                    _repository.STBreakdownLists.AddMultiple(breakdownData);
                                }
                            }
                        }
                    }
                    await _repository.SaveChangesAsync();

                    // 6. Cập nhật SpecialWorkTime và Version cho Invoice vừa xong
                    await GetUpdateSpecialWorkTime(styleGroups, year, true);
                }

                return new OperationResult { Data = $"Đã xử lý xong toàn bộ invoice năm {year}", IsSuccess = true };
            }
            catch (Exception e)
            {
                return new OperationResult { Data = e.Message, IsSuccess = false };
            }
        }

        public async Task<List<STBreakDownListData>> GetUpdateSpecialWorkTime(List<GroupByInvoice> dataGroup, string year, bool IsUpdate)
        {
            List<STBreakDownListData> result = new List<STBreakDownListData>();

            // 1. Lấy nhanh tất cả Invoice và StyleCD cần xử lý để truy vấn 1 lần
            var invoices = dataGroup.Select(x => x.Invoice).Distinct().ToList();
            var styleCodes = dataGroup.Select(x => x.StyleCD).Distinct().ToList();

            // 2. Tải toàn bộ STAnnualExports liên quan vào RAM (Bulk Read)
            var allAnnualExports = await _repository.STAnnualExports
                .FindAll(x => invoices.Contains(x.Invoice) && styleCodes.Contains(x.StyleCD) && x.Year == year)
                .OrderBy(x => x.Invoice)
                .ThenBy(x => x.StyleCD)
                .ThenBy(x => x.StyleName)
                .ThenBy(x => x.SAM)
                .ToListAsync();

            // 3. Tải toàn bộ BreakdownLists liên quan để tránh truy vấn trong vòng lặp
            var allIds = allAnnualExports.Select(x => x.ID).ToList();
            var allBreakdowns = await _repository.STBreakdownLists
                .FindAll(x => allIds.Contains(x.ID))
                .ToListAsync();

            // Group breakdowns theo ID để tìm kiếm nhanh O(1)
            var breakdownLookup = allBreakdowns.GroupBy(x => x.ID).ToDictionary(g => g.Key, g => g.ToList());

            // 4. Xử lý Logic Version và Map dữ liệu vào result
            foreach (var invoiceGroup in allAnnualExports.GroupBy(x => new { x.Invoice, x.StyleCD }))
            {
                int versionIndex = 1;
                string currentStyleName = "";
                decimal? firstSamInGroup = null;

                foreach (var subItem in invoiceGroup)
                {
                    if (!breakdownLookup.ContainsKey(subItem.ID)) continue;

                    var sTBreakDownLists = breakdownLookup[subItem.ID];

                    // Xử lý Version Index
                    if (subItem.StyleName != currentStyleName)
                    {
                        if (currentStyleName != "") versionIndex++;
                        currentStyleName = subItem.StyleName;
                        firstSamInGroup = subItem.SAM; // Lưu SAM của bản đầu tiên trong Group StyleName
                    }

                    STBreakDownListData model = new STBreakDownListData
                    {
                        ID = subItem.ID,
                        Invoice = subItem.Invoice,
                        SAM = subItem.SAM,
                        StyleCode = subItem.StyleCD,
                        ColorName = subItem.Color,
                        StyleName = subItem.StyleName,
                        TotalSAM = sTBreakDownLists.Sum(x => x.RealSAM),
                        LayoutEffRate = subItem.LayoutBalEff,
                        SpecialWorkTime = (float)(subItem.SpecialWorkTime ?? 0),
                        TotalHr = (float)subItem.SAM,
                        sTBreakdownLists = sTBreakDownLists,
                        Version = "V" + versionIndex
                    };

                    result.Add(model);

                    // 5. Nếu IsUpdate = true, cập nhật trực tiếp vào Object đã tracking
                    if (IsUpdate)
                    {
                        // Logic tính SpecialWorkTime: SAM hiện tại - SAM của bản ghi đầu tiên trong nhóm StyleName
                        subItem.SpecialWorkTime = subItem.SAM - (firstSamInGroup ?? subItem.SAM);
                        subItem.Version = model.Version;
                        _repository.STAnnualExports.Update(subItem);
                    }
                }
            }

            // 6. Lưu toàn bộ thay đổi xuống Database 1 lần duy nhất (Batch Update)
            if (IsUpdate)
            {
                await _repository.SaveChangesAsync();
            }

            return result;
        }
    }
}