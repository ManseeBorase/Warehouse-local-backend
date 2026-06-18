using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace WMS.Models;

[Table("BarcodeMaster")]

public class BarcodeMaster

{

    [Key]

    [Column("barcodeid")]

    public Guid barcodeid { get; set; }

    [Column("entitytype")]

    public string? Entitytype { get; set; }

    [Column("entityid")]

    public Guid Entityid { get; set; }

    [Column("barcodetype")]

    public string? Barcodetype { get; set; }

    [Column("encodeddata")]

    public string? Encodeddata { get; set; }

    [Column("printtemplate")]

    public string? Printtemplate { get; set; }

    [Column("barcodeurl")]

    public string? Barcodeurl { get; set; }

    [Column("generatedat")]

    public DateTime? Generatedat { get; set; }

    [Column("generatedbyid")]

    public Guid? Generatedbyid { get; set; }

    [Column("status")]

    public string? Status { get; set; }

}
