using Api._Services.Interfaces;
using Api.Dtos;
using Api.Helpers.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.BreakDown
{
    public class STAnnualExportController : ApiController
    {

        private readonly IAnnualExportService _service;

        public STAnnualExportController(IAnnualExportService service)
        {
            _service = service;
        }

        [HttpPost("upload-excel")]
        [DisableRequestSizeLimit]
        public async Task<OperationResult> UploadExcel([FromForm] ImportExcelRequest dto)
        {
            // 1. Kiểm tra file đầu vào
            if (dto.File == null || dto.File.Length == 0)
            {
                return new OperationResult(false, "Vui lòng chọn file để upload.");
            }

            var extension = Path.GetExtension(dto.File.FileName).ToLower();
            if (extension != ".xlsx" && extension != ".xls")
            {
                return new OperationResult(false, "Định dạng file không hỗ trợ. Vui lòng chọn file Excel.");
            }

            try
            {
                int recordCount = await _service.ImportExcelAsync(dto.File, dto.Year ?? "2024");

                return new OperationResult(true, $"Import thành công {recordCount} dòng dữ liệu.", recordCount);
            }
            catch (Exception ex)
            {
                // Log lỗi chi tiết tại đây (ví dụ: Serilog)
                return new OperationResult(false, "Lỗi trong quá trình xử lý: " + ex.Message);
            }
        }
    }
}