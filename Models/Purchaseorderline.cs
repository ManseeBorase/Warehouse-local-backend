using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class Purchaseorderline
{
        [Key]
        public Guid Polineid { get; set; }
        public Guid Poid { get; set; }
        public Guid Itemid { get; set; }
        public decimal Orderedqty { get; set; }
        public decimal? Receivedqty { get; set; }
        public decimal? Pendingqty { get; set; }
        public decimal Unitprice { get; set; }
        public decimal? Discountpct { get; set; }
        public decimal? Taxpct { get; set; }
        public decimal? Linetotal { get; set; }
        public DateTime? Createdat { get; set; }
}
