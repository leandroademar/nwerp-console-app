using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

[Table("ControleCaixaFechamento")]
public partial class ControleCaixaFechamento
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorCalculado { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorInformado { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Diferenca { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Conferencia { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? PrimeiroDia { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? SegundoDia { get; set; }

    public int? Empresa { get; set; }

    public int? ControleCaixa { get; set; }

    public int? TipoPagamento { get; set; }

    public int? Bandeira { get; set; }
}
