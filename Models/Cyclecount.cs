namespace WMS.Models;
public class Cyclecount
{
        public Guid Cyclecountid { get; set; }
        public string Countsheetnumber { get; set; }
        public DateTime Countdate { get; set; }
        public Guid Warehouseid { get; set; }
        public string Counttype { get; set; }
        public Guid? Zoneid { get; set; }
        public string Status { get; set; }
        public Guid? Countedbyid { get; set; }
        public Guid? Reviewedbyid { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
