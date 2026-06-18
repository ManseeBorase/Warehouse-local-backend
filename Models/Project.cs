namespace WMS.Models;
public class Project
{
        public Guid Projectid { get; set; }
        public string Projectcode { get; set; }
        public string Projectname { get; set; }
        public Guid? Customerid { get; set; }
        public string Siteaddress { get; set; }
        public Guid? Projectmanagerid { get; set; }
        public DateTime? Startdate { get; set; }
        public DateTime? Enddate { get; set; }
        public string Status { get; set; }
        public decimal? Totalbomvalue { get; set; }
        public decimal? Completionpct { get; set; }
        public Guid? Warehouseid { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
