namespace WMS.Models;
public class Company
{
        public Guid Companyid { get; set; }
        public string Companyname { get; set; }
        public string Gstnumber { get; set; }
        public string Pannumber { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Logo { get; set; }
        public string Primarycolor { get; set; }
        public string Customdomain { get; set; }
        public bool? Isactive { get; set; }
        public DateTime? Createdat { get; set; }
}
