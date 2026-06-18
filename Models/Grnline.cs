namespace WMS.Models;
public class Grnline
{
        public Guid Grnlineid { get; set; }
        public Guid Grnid { get; set; }
        public Guid? Polineid { get; set; }
        public Guid Itemid { get; set; }
        public string Lotnumber { get; set; }
        public DateTime? Expirydate { get; set; }
        public decimal Receivedqty { get; set; }
        public decimal? Acceptedqty { get; set; }
        public decimal? Rejectedqty { get; set; }
        public string Inspectionstatus { get; set; }
        public DateTime? Createdat { get; set; }
}
