namespace WMS.Models;
public class Customer
{
        public Guid Customerid { get; set; }
        public string Customercode { get; set; }
        public string Customername { get; set; }
        public string Projectname { get; set; }
        public string Siteaddress { get; set; }
        public string Contactperson { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Gstnumber { get; set; }
        public bool? Isactive { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
