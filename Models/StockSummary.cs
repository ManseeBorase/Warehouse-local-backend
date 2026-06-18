namespace WMS.Models;
public class StockSummary
{
        public long Id { get; set; }
        public string Sku { get; set; }
        public string ItemName { get; set; }
        public decimal? TotalOnHand { get; set; }
        public decimal? ReservedQty { get; set; }
        public decimal? AvailableQty { get; set; }
        public decimal? DamagedQty { get; set; }
        public decimal? Valuation { get; set; }
        public string Warehouse { get; set; }
        public string Category { get; set; }
        public DateTime? ReportDate { get; set; }
        public DateTime? CreatedAt { get; set; }
}
