namespace WMS.Models;
public class ShipmentPackage
{
        public Guid Shipmentpackageid { get; set; }
        public Guid Shipmentid { get; set; }
        public Guid Packageid { get; set; }
        public DateTime? Createdat { get; set; }
}
