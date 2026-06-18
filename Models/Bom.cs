namespace WMS.Models;
public class Bom
{
        public Guid Bomid { get; set; }
        public Guid Projectid { get; set; }
        public Guid? Importedbyid { get; set; }
        public DateTime? Importedat { get; set; }
        public short? Version { get; set; }
        public string Filename { get; set; }
        public string Status { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
