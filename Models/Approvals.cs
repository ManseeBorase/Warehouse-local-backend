using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WMS.Models;

[Table("Approvals")]
public class Approvals
{
    [Key]
    [Column("Approverid")]
    public Guid Approverid { get; set; }

    [Column("Documenttype")]
    public string? Documenttype { get; set; }

    [Column("Documentid")]
    public Guid Documentid { get; set; }

    [Column("Level")]
    public short Level { get; set; }

    [Column("ApproverId")]
    public Guid ApproverId { get; set; }

    [Column("Status")]
    public string? Status { get; set; }

    [Column("Comments")]
    public string? Comments { get; set; }

    [Column("Decidedat")]
    public DateTime? Decidedat { get; set; }

    [Column("Escalatedat")]
    public DateTime? Escalatedat { get; set; }

    [Column("Escalatedtoid")]
    public Guid? Escalatedtoid { get; set; }

    [Column("Createdat")]
    public DateTime? Createdat { get; set; }

    [Column("Updatedat")]
    public DateTime? Updatedat { get; set; }
}