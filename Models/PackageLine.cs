namespace WMS.Models;
public class PackageLine
{
        public Guid Packagelineid { get; set; }
        public Guid Packageid { get; set; }
        public Guid? Picktaskid { get; set; }
        public Guid Itemid { get; set; }
        public string Lotnumber { get; set; }
        public string Serialnumber { get; set; }
        public decimal Packedqty { get; set; }
        public DateTime? Createdat { get; set; }
}
