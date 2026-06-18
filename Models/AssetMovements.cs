using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace WMS.Models;

[Table("AssetMovement")]

public class AssetMovement

{

    [Key]

    [Column("Assetmovementid")]

    public Guid Assetmovementid { get; set; }

    [Column("Assetid")]

    public Guid Assetid { get; set; }

    [Column("Fromwarehouseid")]

    public Guid? Fromwarehouseid { get; set; }

    [Column("Towarehouseid")]

    public Guid? Towarehouseid { get; set; }

    [Column("Fromuserid")]

    public Guid? Fromuserid { get; set; }

    [Column("Touserid")]

    public Guid? Touserid { get; set; }

    [Column("Movementdate")]

    public DateTime? Movementdate { get; set; }

    [Column("Movementtype")]

    public string? Movementtype { get; set; }

    [Column("Remarks")]

    public string? Remarks { get; set; }

}
