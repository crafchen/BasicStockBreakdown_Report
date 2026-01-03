using Api._Services.Interfaces;
using Api.Helpers.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class BreakdownController : ApiController
    {
        private readonly ISTBreakDownListService _service;

        public BreakdownController(ISTBreakDownListService service)
        {
            _service = service;
        }

        [HttpPost("sync-all-by-year")]
        public async Task<OperationResult> SyncAllByYear( string year)
        {
            try
            {
                var result = await _service.InserSTBreakDownList(year);
                return result;
            }
            catch (Exception ex)
            {
                return new OperationResult(false, "Lỗi trong quá trình xử lý: " + ex.Message);
            }
        }
    }
}