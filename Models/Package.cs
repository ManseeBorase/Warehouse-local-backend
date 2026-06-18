namespace WMS.Models;
public class Package
{
        public Guid Packageid { get; set; }
        public string Packagenumber { get; set; }
        public Guid? Projectid { get; set; }
        public string Stagecode { get; set; }
        public Guid? Packedbyid { get; set; }
        public DateTime? Packedat { get; set; }
        public string Status { get; set; }
        public decimal? Weightkg { get; set; }
        public decimal? Lengthcm { get; set; }
        public decimal? Widthcm { get; set; }
        public decimal? Heightcm { get; set; }
        public string Barcodeurl { get; set; }
        public string Labeltemplate { get; set; }
        public DateTime? Printedat { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
