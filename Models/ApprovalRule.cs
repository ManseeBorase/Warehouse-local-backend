using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace WMS.Models;

[Table("ApprovalRule")]

public class ApprovalRule

{

    [Key]

    [Column("Ruleid ")]

    public Guid Ruleid { get; set; }

    [Column("Documenttype")]

    public string? Documenttype { get; set; }

    [Column("Approvallevel")]

    public short Approvallevel { get; set; }

    [Column("Rolename")]

    public string? Rolename { get; set; }

    [Column("Amountthreshold")]

    public decimal? Amountthreshold { get; set; }

    [Column("Slahours")]

    public int? Slahours { get; set; }

    [Column("Isactive")]

    public bool? Isactive { get; set; }

    [Column("Createdat")]

    public DateTime? Createdat { get; set; }

}
