using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Models;

namespace Api.Dtos
{
    public class STBreakDownListData
    {
        public int ID { get; set; }
        public string Invoice { get; set; }
        public string StyleCode { get; set; }
        public string StyleName { get; set; }
        public string ColorName { get; set; }
        public string Version { get; set; }
        public List<STBreakdownLists> sTBreakdownLists { get; set; }

        public decimal? TotalSAM { get; set; }
        public decimal? SAM { get; set; }
        public decimal? LayoutEffRate { get; set; }
        public float SpecialWorkTime { get; set; }
        public float TotalHr { get; set; }
    }
}