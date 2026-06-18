using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace WMS.Models;

[Table("Bin")]

public class Bin

{

    [Key]

    [Column("binid")]

    public Guid binid { get; set; }

    [Column("shelfid")]

    public Guid Shelfid { get; set; }

    [Column("bincode")]

    public string? Bincode { get; set; }

    [Column("capacityweightkg")]

    public decimal Capacityweightkg { get; set; }

    [Column("capacityvolumel")]

    public decimal? Capacityvolumel { get; set; }

    [Column("mixrule")]

    public string? Mixrule { get; set; }

    [Column("isfrozen")]

    public bool? Isfrozen { get; set; }

    [Column("barcodeurl")]

    public string? Barcodeurl { get; set; }

}
