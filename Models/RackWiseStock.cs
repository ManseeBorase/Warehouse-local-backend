namespace WMS.Models;
public class RackWiseStock
{
        public long Id { get; set; }
        public string Warehouse { get; set; }
        public string ZoneName { get; set; }
        public string RackName { get; set; }
        public int? TotalSkus { get; set; }
        public decimal? TotalQty { get; set; }
        public decimal? CapacityUsedPercent { get; set; }
        public DateTime? CreatedAt { get; set; }
}
