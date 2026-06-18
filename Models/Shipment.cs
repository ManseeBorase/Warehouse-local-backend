namespace WMS.Models;
public class Shipment
{
        public Guid Shipmentid { get; set; }
        public string Shipmentnumber { get; set; }
        public string Shipmenttype { get; set; }
        public Guid? Projectid { get; set; }
        public Guid Customerid { get; set; }
        public Guid Sourcewarehouseid { get; set; }
        public string Deliveryaddress { get; set; }
        public DateTime? Shipmentdate { get; set; }
        public DateTime? Deliverydate { get; set; }
        public string Vehiclenumber { get; set; }
        public string Drivername { get; set; }
        public string Drivermobile { get; set; }
        public string Transportmode { get; set; }
        public string Couriername { get; set; }
        public string Lrnumber { get; set; }
        public string Ewaybillnumber { get; set; }
        public DateTime? Ewaybillexpiry { get; set; }
        public decimal? Totalweightkg { get; set; }
        public string Status { get; set; }
        public Guid? Dispatchedbyid { get; set; }
        public DateTime? Dispatchedat { get; set; }
        public string Pod { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
