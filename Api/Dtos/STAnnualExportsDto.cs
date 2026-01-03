using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Dtos
{
    public class STAnnualExportsDto
    {
        public int ID { get; set; }

        public string SKUCode { get; set; }

        public decimal? QtyPCS { get; set; }

        public decimal? UnitPrice { get; set; }

        public decimal? Amount { get; set; }

        public string Invoice { get; set; }

        public string PurchaseOrder { get; set; }

        public string Carrier { get; set; }

        public DateTime? ETD_CTG { get; set; }

        public DateTime? DateBL { get; set; }

        public string Destination { get; set; }

        public string BillOfLoading { get; set; }

        public decimal? QtyPackingCTN { get; set; }

        public string Container { get; set; }

        public string Week { get; set; }

        public DateTime? DateDue { get; set; }

        public string Range { get; set; }

        public string Brand { get; set; }

        public string ProdOrder { get; set; }

        public string StyleCD { get; set; }

        public string StyleName { get; set; }

        public string Color { get; set; }

        public decimal? FOB { get; set; }

        public decimal? SAM { get; set; }

        public decimal? LayoutBalEff { get; set; }

        public decimal? Factory { get; set; }

        public decimal? CMT { get; set; }

        public decimal? AmtCMT { get; set; }

        public decimal? CostMat { get; set; }

        public decimal? CostMatFreight { get; set; }

        public decimal? MU { get; set; }

        public decimal? CostProductFreight { get; set; }

        public string Remarks { get; set; }

        public decimal? SpecialWorkTime { get; set; }

        public string Version { get; set; }

        public string Year { get; set; }
    }
}