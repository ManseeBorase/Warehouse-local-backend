using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WMS.Models;


[Table("AgingReports")]
public class AgingReports
{

    [Key]

    [Column("Id")]

    public long Id { get; set; }


    [Column("sku")]

    public string? Sku { get; set; }


    [Column("lot_no")]

    public string? LotNo { get; set; }


    [Column("received_date")]

    public DateTime? ReceivedDate { get; set; }


    [Column("age_days")]

    public int? AgeDays { get; set; }


    [Column("quantity")]

    public decimal? Quantity { get; set; }


    [Column("value")]

    public decimal? Value { get; set; }


    [Column("AbcClass")]

    public string? AbcClass { get; set; }


    [Column("warehouse")]

    public string? Warehouse { get; set; }


    [Column("category")]

    public string? Category { get; set; }


    [Column("created_at")]

    public DateTime? CreatedAt { get; set; }

}