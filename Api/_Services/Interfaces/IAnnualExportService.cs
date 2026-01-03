using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Configurations;

namespace Api._Services.Interfaces
{
     [DependencyInjectionAttribute(ServiceLifetime.Scoped)]
    public interface IAnnualExportService
    {
        Task<int> ImportExcelAsync(IFormFile file, string year);
    }
}