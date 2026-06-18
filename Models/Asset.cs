using System.ComponentModel.DataAnnotations.Schema;

namespace WMS.Models;

public class Asset
{
    [Column("Assetid")]
    public Guid Assetid { get; set; }

    [Column("Assettag")]
    public string? Assettag { get; set; }

    [Column("Assetname")]
    public string? Assetname { get; set; }

    [Column("Assetcategory")]
    public string? Assetcategory { get; set; }
    
    [Column("Warehouseid")]
    public Guid Warehouseid { get; set; }

    [Column("Binid")]
    public Guid? Binid { get; set; }

    [Column("Assignedtoid")]
    public Guid? Assignedtoid { get; set; }

    [Column("Assignedat")]
    public DateTime? Assignedat { get; set; }

    [Column("Serialnumber")]
    public string? Serialnumber { get; set; }

    [Column("Purchasedate")]
    public DateTime? Purchasedate { get; set; }

    [Column("Purchasecost")]
    public decimal? Purchasecost { get; set; }

    [Column("Warrantyexpiry")]
    public DateTime? Warrantyexpiry { get; set; }

    [Column("Calibrationdate")]
    public DateTime? Calibrationdate { get; set; }

    [Column("Nextcalibrationdate")]
    public DateTime? Nextcalibrationdate { get; set; }

    [Column("Status")]
    public string? Status { get; set; }

    [Column("Barcodeurl")]
    public string? Barcodeurl { get; set; }

    [Column("Createdat")]
    public DateTime? Createdat { get; set; }

    [Column("Updatedat")]
    public DateTime? Updatedat { get; set; }
}