using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class Purchaserequisitionline
{
        [Key]
        public Guid Prlineid { get; set; }
        public Guid Prid { get; set; }
        public Guid Itemid { get; set; }
        public decimal Requiredqty { get; set; }
        public decimal? Approvedqty { get; set; }
        public decimal? Estimatedunitprice { get; set; }
        public string Justification { get; set; }
        public DateTime? Createdat { get; set; }
}
