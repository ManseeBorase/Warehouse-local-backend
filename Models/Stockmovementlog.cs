using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class Stockmovementlog
{
        [Key]
        public Guid Movementid { get; set; }
        public string Transactionnumber { get; set; }
        public string Movementtype { get; set; }
        public string Referencetype { get; set; }
        public Guid? Referenceid { get; set; }
        public Guid Itemid { get; set; }
        public string Lotnumber { get; set; }
        public string Serialnumber { get; set; }
        public Guid? Projectid { get; set; }
        public string Stagecode { get; set; }
        public Guid? Sourcebinid { get; set; }
        public Guid? Destinationbinid { get; set; }
        public decimal Qty { get; set; }
        public Guid? Uomid { get; set; }
        public Guid? Performedbyid { get; set; }
        public DateTime? Performedat { get; set; }
        public string Remarks { get; set; }
        public string Ipaddress { get; set; }
        public DateTime? Createdat { get; set; }
}
