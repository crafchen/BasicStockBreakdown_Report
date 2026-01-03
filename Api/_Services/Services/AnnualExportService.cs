using System.Data;
// using Aspose.Cells;
using Api._Repositories;
using Api._Services.Interfaces;
using Api.Models;
using Aspose.Cells;
using AutoMapper;

namespace Api._Services.Services
{
    public class AnnualExportService : IAnnualExportService
    {
        private readonly IRepositoryAccessor _repository;
        private readonly IMapper _mapper;
        private readonly MapperConfiguration _mapperConfiguration;
        public AnnualExportService(
            IRepositoryAccessor repository,
            IMapper mapper,
            MapperConfiguration mapperConfiguration
        )
        {
            _repository = repository;
            _mapper = mapper;
            _mapperConfiguration = mapperConfiguration;
        }

        public async Task<int> ImportExcelAsync(IFormFile file, string year)
        {
            var list = new List<STAnnualExports>();

            // Đọc file từ Stream
            using (var stream = file.OpenReadStream())
            {
                // Khởi tạo Workbook của Aspose
                Workbook workbook = new Workbook(stream);

                // Lấy Sheet đầu tiên (hoặc theo tên nếu cần: workbook.Worksheets["Sheet1"])
                Worksheet worksheet = workbook.Worksheets[0];

                // Chuyển dữ liệu từ ô A1 đến cuối sheet thành DataTable
                // Tham số: dòng bắt đầu, cột bắt đầu, tổng số dòng, tổng số cột, có lấy header không
                int startRow = 4;
                int startCol = 0;
                int totalRows = worksheet.Cells.MaxDataRow - startRow + 1;
                int totalCols = worksheet.Cells.MaxDataColumn + 1;

                DataTable dt = worksheet.Cells.ExportDataTable(startRow, startCol, totalRows, totalCols, false);

                foreach (DataRow row in dt.Rows)
                {
                    var entity = new STAnnualExports
                    {
                        SKUCode = row[0]?.ToString()?.Trim(),
                        QtyPCS = TryGetDecimal(row[1]),
                        UnitPrice = TryGetDecimal(row[2]),
                        Amount = TryGetDecimal(row[4]),
                        Invoice = row[5]?.ToString()?.Trim(),
                        PurchaseOrder = row[6]?.ToString()?.Trim(),
                        Carrier = row[7]?.ToString()?.Trim(),
                        ETD_CTG = TryGetDateTime(row[8]),
                        DateBL = TryGetDateTime(row[9]),
                        Destination = row[11]?.ToString()?.Trim(),
                        BillOfLoading = row[12]?.ToString()?.Trim(),
                        QtyPackingCTN = TryGetDecimal(row[13]),
                        Container = row[14]?.ToString()?.Trim(),
                        Week = row[15]?.ToString()?.Trim(),
                        DateDue = TryGetDateTime(row[16]),
                        Range = row[17]?.ToString()?.Trim(),
                        Brand = row[18]?.ToString()?.Trim(),

                        StyleCD = row[21]?.ToString()?.Trim(),
                        StyleName = row[22]?.ToString()?.Trim(),
                        Color = row[23]?.ToString()?.Trim(),
                        FOB = TryGetDecimal(row[24]),

                        SAM = TryGetDecimal(row[25]),

                        LayoutBalEff = TryGetDecimal(row[26]),
                        Factory = TryGetDecimal(row[27]),
                        CMT = TryGetDecimal(row[28]),
                        AmtCMT = TryGetDecimal(row[29]),
                        CostMat = TryGetDecimal(row[30]),
                        Remarks = row[33]?.ToString()?.Trim(),

                        Year = year,
                        Version = null
                    };
                    list.Add(entity);
                }
            }

            if (list.Any())
            {
                _repository.STAnnualExports.AddMultiple(list);
                await _repository.SaveChangesAsync();
            }

            return list.Count;
        }

        private decimal? TryGetDecimal(object value)
        {
            if (value == null || value == DBNull.Value) return null;
            if (decimal.TryParse(value.ToString(), out decimal result)) return result;
            return null;
        }

        private DateTime? TryGetDateTime(object value)
        {
            if (value == null || value == DBNull.Value) return null;
            if (DateTime.TryParse(value.ToString(), out DateTime result)) return result;
            return null;
        }
    }
}