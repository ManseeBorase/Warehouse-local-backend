using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class Stocktransferline
{
         [Key]
        public Guid Transferlineid { get; set; }
        public Guid Transferid { get; set; }
        public Guid Itemid { get; set; }
        public string Lotnumber { get; set; }
        public decimal Requestedqty { get; set; }
        public decimal? Shippedqty { get; set; }
        public decimal? Receivedqty { get; set; }
        public Guid Sourcebinid { get; set; }
        public Guid? Destbinid { get; set; }
        public DateTime? Createdat { get; set; }
}
