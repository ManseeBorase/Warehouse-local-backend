namespace WMS.Models;
public class Grn
{
        public Guid Grnid { get; set; }
        public string Grnnumber { get; set; }
        public Guid? Poid { get; set; }
        public Guid Vendorid { get; set; }
        public string Receipttype { get; set; }
        public string Invoicenumber { get; set; }
        public DateTime? Invoicedate { get; set; }
        public string Vehiclenumber { get; set; }
        public Guid? Receivedbyid { get; set; }
        public DateTime? Receivedat { get; set; }
        public Guid? Dockzoneid { get; set; }
        public string Status { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
