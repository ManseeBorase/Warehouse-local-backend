namespace WMS.Models;
public class Item
{
        public Guid Itemid { get; set; }
        public string Skucode { get; set; }
        public string Itemname { get; set; }
        public string Description { get; set; }
        public Guid? Categoryid { get; set; }
        public Guid? Subcategoryid { get; set; }
        public Guid? Manufacturerid { get; set; }
        public string Partnumber { get; set; }
        public Guid? Uomid { get; set; }
        public decimal? Weightkg { get; set; }
        public decimal? Lengthmm { get; set; }
        public decimal? Widthmm { get; set; }
        public decimal? Heightmm { get; set; }
        public string Hsncode { get; set; }
        public bool? Serialrequired { get; set; }
        public bool? Batchrequired { get; set; }
        public decimal? Minstockqty { get; set; }
        public decimal? Maxstockqty { get; set; }
        public decimal? Reorderlevel { get; set; }
        public decimal? Reorderqty { get; set; }
        public int? Leadtimedays { get; set; }
        public string Barcodetype { get; set; }
        public string Barcodevalue { get; set; }
        public string Barcodeimageurl { get; set; }
        public decimal? Standardcost { get; set; }
        public bool? Isactive { get; set; }
        public DateTime? Createdat { get; set; }
}
