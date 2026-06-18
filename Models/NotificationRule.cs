using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class NotificationRule
{
          [Key]
        public Guid Ruleid { get; set; }
        public string Alerttype { get; set; }
        public string Triggercondition { get; set; }
        public string Channel { get; set; }
        public string Recipientrole { get; set; }
        public bool? Isactive { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
