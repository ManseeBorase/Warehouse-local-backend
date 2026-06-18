using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class CustomerReturn
{
        [Key]   
        public Guid Crnid { get; set; }
        public string Crnnumber { get; set; }
        public Guid Customerid { get; set; }
        public Guid? Shipmentid { get; set; }
        public DateTime Returndate { get; set; }
        public string Returnreason { get; set; }
        public string Status { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
