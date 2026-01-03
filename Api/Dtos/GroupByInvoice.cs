using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Dtos
{
    public class GroupByInvoice
    {
        public string Invoice { get; set; }
        public string StyleCD { get; set; }
        public decimal? SAM { get; set; }
    }
}