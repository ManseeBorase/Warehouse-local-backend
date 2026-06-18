using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class Cyclecountline
{
    [Key]
        public Guid Countlineid { get; set; }
        public Guid Cyclecountid { get; set; }
        public Guid Binid { get; set; }
        public Guid Itemid { get; set; }
        public string Lotnumber { get; set; }
        public decimal? Systemqty { get; set; }
        public decimal? Physicalqty { get; set; }
        public decimal? Varianceqty { get; set; }
        public decimal? Variancepct { get; set; }
        public decimal? Adjustedqty { get; set; }
        public string Adjustmentstatus { get; set; }
        public DateTime? Createdat { get; set; }
}
