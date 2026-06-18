using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class PickWave
{
         [Key]
        public Guid Waveid { get; set; }
        public string Wavenumber { get; set; }
        public string Wavetype { get; set; }
        public Guid? Projectid { get; set; }
        public string Stagecode { get; set; }
        public Guid? Createdbyid { get; set; }
        public string Status { get; set; }
        public bool? Autorouteoptimized { get; set; }
        public DateTime? Releasedat { get; set; }
        public DateTime? Completedat { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
