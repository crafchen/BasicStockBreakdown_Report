using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Api._Repositories;
using Api._Services.Interfaces;
using Api.Helpers.Utilities;
using Api.Models;

namespace Api._Services.Services
{
    public class BreakdownSheetService : IBreakdownSheetService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IRepositoryAccessor _repository;
        public BreakdownSheetService(IWebHostEnvironment env, IRepositoryAccessor repository)
        {
            _env = env;
            _repository = repository;
        }

        public async Task<OperationResult> SyncFilesFromFolder(string targetFolderPath, string year)
        {
            string exePath = Path.Combine(_env.WebRootPath, "tools", "ExcelParser.exe");

            if (!File.Exists(exePath))
                throw new FileNotFoundException("Không tìm thấy file thực thi tại: " + exePath);

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = exePath,
                UseShellExecute = false,
                RedirectStandardOutput = true, // Lấy kết quả trả về
                RedirectStandardInput = true,  // Để truyền đường dẫn folder vào
                CreateNoWindow = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8
            };

            using (Process process = Process.Start(startInfo))
            {
                using (StreamWriter sw = process.StandardInput)
                {
                    if (sw.BaseStream.CanWrite)
                    {
                        // Truyền đường dẫn folder cho EXE
                        await sw.WriteLineAsync(targetFolderPath);
                    }
                }

                // 3. Đọc kết quả JSON từ console của EXE
                string jsonOutput = await process.StandardOutput.ReadToEndAsync();
                process.WaitForExit();

                string cleanJson = FilterJsonOnly(jsonOutput);

                if (!string.IsNullOrEmpty(cleanJson))
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var rawData = JsonSerializer.Deserialize<List<STBreakdownSheetFileNames>>(cleanJson, options);

                    if (rawData != null)
                    {
                        foreach (var item in rawData)
                        {
                            item.Year = year;
                            if (!_repository.STBreakdownSheetFileNames.Any(x => x.FileName == item.FileName))
                            {
                                _repository.STBreakdownSheetFileNames.Add(item);
                            }
                        }
                        await _repository.SaveChangesAsync();
                        return new OperationResult(true, "Đồng bộ dữ liệu thành công.");
                    }
                }
            }
            return new OperationResult(false, "Có lỗi xảy ra trong quá trình xử lý.");
        }

        private string FilterJsonOnly(string input)
        {
            int startIndex = input.IndexOf("[");
            int endIndex = input.LastIndexOf("]");
            if (startIndex != -1 && endIndex != -1)
            {
                return input.Substring(startIndex, endIndex - startIndex + 1);
            }
            return "";
        }
    }
}