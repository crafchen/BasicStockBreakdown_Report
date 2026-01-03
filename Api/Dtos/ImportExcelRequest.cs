using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Dtos
{
    public class ImportExcelRequest
    {
        public IFormFile File { get; set; }
        public string Year { get; set; } = "2024";
    }
}