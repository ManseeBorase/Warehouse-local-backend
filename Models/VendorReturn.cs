using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class VendorReturn
{
        [Key]
        public Guid Vrnid { get; set; }
        public string Vrnnumber { get; set; }
        public Guid Vendorid { get; set; }
        public Guid? Grnid { get; set; }
        public DateTime Returndate { get; set; }
        public string Returnreason { get; set; }
        public string Status { get; set; }
        public Guid? Approvedbyid { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
