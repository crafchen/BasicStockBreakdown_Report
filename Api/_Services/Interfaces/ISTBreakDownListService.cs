using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Configurations;
using Api.Helpers.Utilities;

namespace Api._Services.Interfaces
{
    [DependencyInjectionAttribute(ServiceLifetime.Scoped)]
    public interface ISTBreakDownListService
    {
        Task<OperationResult> InserSTBreakDownList( string year);
    }
}