namespace WMS.Models;
public class FastMovingStock
{
        public long Id { get; set; }
        public string Sku { get; set; }
        public int? MovementsPerMonth { get; set; }
        public decimal? TotalQtyOut { get; set; }
        public decimal? ValueOut { get; set; }
        public string Warehouse { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public DateTime? CreatedAt { get; set; }
}
