using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("AbcAnalysis")]
public class AbcAnalysis
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("sku")]
    public string? Sku { get; set; }

    [Column("annual_consumption_value")]
    public decimal AnnualConsumptionValue { get; set; }

    [Column("percentage_of_total")]
    public decimal PercentageOfTotal { get; set; }

    [Column("abc_class")]
    public string? AbcClass { get; set; }

    [Column("warehouse")]
    public string? Warehouse { get; set; }

    [Column("category")]
    public string? Category { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}