namespace WMS.Models;
public class Warehouse
{
        public Guid Warehouseid { get; set; }
        public Guid Branchid { get; set; }
        public string Warehousecode { get; set; }
        public string Warehousename { get; set; }
        public string Address { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string Timezone { get; set; }
        public decimal? Totalareasqft { get; set; }
        public Guid? Defaultdockzoneid { get; set; }
        public bool? Isactive { get; set; }
}
