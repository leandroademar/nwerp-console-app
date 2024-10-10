using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

[Table("Funcionario")]
public partial class Funcionario
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    [StringLength(80)]
    public string? RazaoSocial { get; set; }

    [StringLength(80)]
    public string? Nome { get; set; }

    [StringLength(26)]
    public string? TelefoneCelular { get; set; }

    public bool? OfflineSync { get; set; }

    public bool? OperadorCaixa { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? PercentualDescontoPermitido { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorDescontoPermitido { get; set; }

    [StringLength(1)]
    public string? Situacao { get; set; }

    public int? IdFuncionarioIntegracao { get; set; }

    public bool? NaoUtilizaPainel { get; set; }

    public bool? UtilizaPrecoDeCompra { get; set; }

    public int? Empresa { get; set; }

    public int? Pessoa { get; set; }

    public int? Usuario { get; set; }

    public int? Funcao { get; set; }

    public int? Turno { get; set; }

    public int? AmbienteVenda { get; set; }

    public int? Quadrante { get; set; }

    public bool? PermiteAddSaldoCortesia { get; set; }

    public bool? PermiteAlterarPrecoNaVenda { get; set; }
}
