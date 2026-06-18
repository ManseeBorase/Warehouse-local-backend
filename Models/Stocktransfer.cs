using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class Stocktransfer
{
        [Key]
        public Guid Transferid { get; set; }
        public string Transfernumber { get; set; }
        public Guid Sourcewarehouseid { get; set; }
        public Guid Destwarehouseid { get; set; }
        public Guid? Requestedbyid { get; set; }
        public DateTime? Transferdate { get; set; }
        public string Status { get; set; }
        public Guid? Approvedbyid { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
