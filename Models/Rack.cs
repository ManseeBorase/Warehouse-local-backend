namespace WMS.Models;
public class Rack
{
        public Guid Rackid { get; set; }
        public Guid Zoneid { get; set; }
        public string Rackcode { get; set; }
        public decimal? Positionx { get; set; }
        public decimal? Positiony { get; set; }
        public decimal? Positionz { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public string Orientation { get; set; }
        public int Levelcount { get; set; }
}
