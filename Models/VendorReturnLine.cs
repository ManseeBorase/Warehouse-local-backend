using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class VendorReturnLine
{
         [Key]
        public Guid Vrnlineid { get; set; }
        public Guid Vrnid { get; set; }
        public Guid Itemid { get; set; }
        public string Lotnumber { get; set; }
        public decimal Returnqty { get; set; }
        public string Returnreason { get; set; }
        public DateTime? Createdat { get; set; }
}
