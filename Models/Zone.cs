namespace WMS.Models;
public class Zone
{
        public Guid Zoneid { get; set; }
        public Guid Warehouseid { get; set; }
        public string Zonecode { get; set; }
        public string Zonename { get; set; }
        public string Zonetype { get; set; }
        public string Stageassignment { get; set; }
        public string Colorhex { get; set; }
        public decimal? Positionx { get; set; }
        public decimal? Positiony { get; set; }
}
