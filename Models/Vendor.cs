namespace WMS.Models;
public class Vendor
{
        public Guid Vendorid { get; set; }
        public string Vendorcode { get; set; }
        public string Vendorname { get; set; }
        public string Contactperson { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Gstnumber { get; set; }
        public string Pannumber { get; set; }
        public string Addressline1 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Pincode { get; set; }
        public string Paymentterms { get; set; }
        public decimal? Creditlimit { get; set; }
        public short? Rating { get; set; }
        public bool? Isapproved { get; set; }
        public string Blacklistreason { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
