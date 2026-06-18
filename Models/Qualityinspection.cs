using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class Qualityinspection
{
        [Key]
        public Guid Inspectionid { get; set; }
        public string Inspectionnumber { get; set; }
        public Guid Grnid { get; set; }
        public Guid Grnlineid { get; set; }
        public Guid Itemid { get; set; }
        public string Lotnumber { get; set; }
        public string Serialnumber { get; set; }
        public Guid? Inspectorid { get; set; }
        public DateTime? Inspectedat { get; set; }
        public string Inspectiontype { get; set; }
        public decimal? Sampleqty { get; set; }
        public decimal? Passqty { get; set; }
        public decimal? Failqty { get; set; }
        public decimal? Holdqty { get; set; }
        public string Result { get; set; }
        public string Failurereason { get; set; }
        public string Inspectionnotes { get; set; }
        public string Attachmenturl { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
