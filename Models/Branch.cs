namespace WMS.Models;
public class Branch
{
        public Guid Branchid { get; set; }
        public Guid Companyid { get; set; }
        public string Branchname { get; set; }
        public string Branchcode { get; set; }
        public string Address { get; set; }
        public bool? Isheadoffice { get; set; }
}
