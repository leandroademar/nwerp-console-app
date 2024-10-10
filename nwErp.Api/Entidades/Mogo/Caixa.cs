using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

[Table("Caixa")]
public partial class Caixa
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    public bool? OfflineSync { get; set; }

    [StringLength(60)]
    public string? Descricao { get; set; }

    [Column("CodPDV")]
    public int? CodPdv { get; set; }

    [StringLength(255)]
    public string? UrlPaf { get; set; }

    [StringLength(255)]
    public string? UrlPafSecond { get; set; }

    [Column("CNPJ_Second")]
    [StringLength(18)]
    public string? CnpjSecond { get; set; }

    public bool? UtilizaCaixaSecond { get; set; }

    public int? Empresa { get; set; }

    public int? Estabelecimento { get; set; }

    public int? PainelImpressora { get; set; }

    public int? PainelImpressoraDelivery { get; set; }

    public int? Gaveta { get; set; }

    public int? ContaBancaria { get; set; }

    public bool? RestaurarSaldoUltimoFechamento { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorSangria { get; set; }
}
