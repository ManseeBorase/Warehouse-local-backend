namespace WMS.Models;
public class PickTask
{
        public Guid Picktaskid { get; set; }
        public Guid Waveid { get; set; }
        public Guid? Bomlineid { get; set; }
        public Guid Itemid { get; set; }
        public Guid Sourcebinid { get; set; }
        public decimal Requestedqty { get; set; }
        public decimal? Pickedqty { get; set; }
        public decimal? Shortqty { get; set; }
        public Guid? Assignedtoid { get; set; }
        public string Status { get; set; }
        public DateTime? Startedat { get; set; }
        public DateTime? Completedat { get; set; }
        public string Lotnumber { get; set; }
        public string Serialnumber { get; set; }
        public Guid? Stagingbinid { get; set; }
        public string Exceptionreason { get; set; }
        public int? Sequenceno { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
