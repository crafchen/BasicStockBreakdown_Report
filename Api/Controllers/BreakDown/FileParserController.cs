using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Api._Services.Interfaces;
using Api.Helpers.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

public class SyncRequest
{
    public string FolderPath { get; set; }
    public string Year { get; set; }
}

namespace Api.Controllers.BreakDown
{
    public class FileParserController : ApiController
    {
        private readonly IBreakdownSheetService _service;
        public FileParserController(IBreakdownSheetService service)
        {
            _service = service;
        }

        [HttpPost("sync")]
        public async Task<OperationResult> Sync([FromBody] SyncRequest request)
        {
            var result = await _service.SyncFilesFromFolder(request.FolderPath, request.Year);
            return result;
        }

    }
}