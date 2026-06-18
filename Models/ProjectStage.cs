using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class ProjectStage
{
        [Key]
        public Guid Stageid { get; set; }
        public Guid Projectid { get; set; }
        public string Stagecode { get; set; }
        public string Stagename { get; set; }
        public string Status { get; set; }
        public DateTime? Plannedstartdate { get; set; }
        public DateTime? Plannedenddate { get; set; }
        public DateTime? Actualstartdate { get; set; }
        public DateTime? Actualenddate { get; set; }
        public decimal? Completionpct { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
