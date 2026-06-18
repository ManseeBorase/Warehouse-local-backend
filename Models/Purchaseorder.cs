using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class Purchaseorder
{
        [Key]
        public Guid Poid { get; set; }
        public string Ponumber { get; set; }
        public Guid? Prid { get; set; }
        public Guid Vendorid { get; set; }
        public Guid? Warehouseid { get; set; }
        public DateTime Podate { get; set; }
        public DateTime? Expecteddeliverydate { get; set; }
        public string Paymentterms { get; set; }
        public string Currencycode { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Taxamount { get; set; }
        public decimal? Totalamount { get; set; }
        public string Status { get; set; }
        public Guid? Approvedbyid { get; set; }
        public DateTime? Approvedat { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
