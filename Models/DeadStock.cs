namespace WMS.Models;
public class DeadStock
{
        public long Id { get; set; }
        public string Sku { get; set; }
        public DateTime? LastMovementDate { get; set; }
        public decimal? OnHandQty { get; set; }
        public int? DaysInactive { get; set; }
        public decimal? StockValue { get; set; }
        public string Warehouse { get; set; }
        public DateTime? CreatedAt { get; set; }
}
