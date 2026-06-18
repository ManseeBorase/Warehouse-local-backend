namespace WMS.Models;
public class BinWiseStock
{
        public long Id { get; set; }
        public string Warehouse { get; set; }
        public string ZoneName { get; set; }
        public string RackName { get; set; }
        public string BinName { get; set; }
        public string Sku { get; set; }
        public string LotNo { get; set; }
        public decimal? OnHandQty { get; set; }
        public decimal? ReservedQty { get; set; }
        public decimal? CapacityPercent { get; set; }
        public DateTime? LastMovement { get; set; }
        public DateTime? CreatedAt { get; set; }
}
