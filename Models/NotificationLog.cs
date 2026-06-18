using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class NotificationLog
{
        [Key]
        public Guid Notificationid { get; set; }
        public Guid Ruleid { get; set; }
        public string Entitytype { get; set; }
        public Guid? Entityid { get; set; }
        public Guid? Recipientuserid { get; set; }
        public string Channel { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
        public DateTime? Sentat { get; set; }
        public DateTime? Readat { get; set; }
        public DateTime? Createdat { get; set; }
}
