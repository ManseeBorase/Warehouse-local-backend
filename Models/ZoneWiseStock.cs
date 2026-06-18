namespace WMS.Models;
public class ZoneWiseStock
{
        public long Id { get; set; }
        public string Warehouse { get; set; }
        public string ZoneName { get; set; }
        public string ZoneType { get; set; }
        public string Stage { get; set; }
        public decimal? TotalOnHand { get; set; }
        public decimal? TotalValue { get; set; }
        public int? BinCount { get; set; }
        public DateTime? CreatedAt { get; set; }
}
