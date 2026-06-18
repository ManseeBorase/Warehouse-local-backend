namespace WMS.Models;
public class BomLine
{
        public Guid Bomlineid { get; set; }
        public Guid Bomid { get; set; }
        public Guid Itemid { get; set; }
        public string Stagecode { get; set; }
        public decimal Requiredqty { get; set; }
        public decimal? Allocatedqty { get; set; }
        public decimal? Pickedqty { get; set; }
        public decimal? Packedqty { get; set; }
        public Guid? Substituteitemids { get; set; }
        public string Remarks { get; set; }
        public DateTime? Createdat { get; set; }
}
