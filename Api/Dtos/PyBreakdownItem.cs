using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Dtos
{
    public class PyBreakdownItem
    {
        public int SerialNo { get; set; }
        public string PartsName { get; set; }
        public string OperationSeq { get; set; }
        public string OperationDesc { get; set; }
        public string TypeOfMachine { get; set; }
        public decimal SAM { get; set; }
    }
}