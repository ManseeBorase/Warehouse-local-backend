using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class Stockledger
{
         [Key]
        public Guid Stockid { get; set; }
        public Guid Warehouseid { get; set; }
        public Guid Binid { get; set; }
        public Guid Itemid { get; set; }
        public string Lotnumber { get; set; }
        public string Serialnumber { get; set; }
        public Guid? Projectid { get; set; }
        public string Stagecode { get; set; }
        public decimal? Onhandqty { get; set; }
        public decimal? Reservedqty { get; set; }
        public decimal? Damagedqty { get; set; }
        public decimal? Blockedqty { get; set; }
        public decimal? Intransitqty { get; set; }
        public DateTime? Lastmovementat { get; set; }
        public string Lastmovementtype { get; set; }
        public decimal? Valuationcost { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
