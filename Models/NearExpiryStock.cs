namespace WMS.Models;
public class NearExpiryStock
{
        public long Id { get; set; }
        public string Sku { get; set; }
        public string LotNo { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal? OnHandQty { get; set; }
        public int? DaysToExpiry { get; set; }
        public DateTime? CreatedAt { get; set; }
}
