using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class Purchaserequisition
{
        [Key]
        public Guid Prid { get; set; }
        public string Prnumber { get; set; }
        public Guid? Requestedbyid { get; set; }
        public Guid? Departmentid { get; set; }
        public Guid? Projectid { get; set; }
        public string Priority { get; set; }
        public DateTime? Requiredbydate { get; set; }
        public string Status { get; set; }
        public short? Approvallevel { get; set; }
        public string Remarks { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
