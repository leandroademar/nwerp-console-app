using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

[Table("ControleCaixa")]
public partial class ControleCaixa
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataAbertura { get; set; }

    [StringLength(8)]
    public string? HoraAberturaTxt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataFechamento { get; set; }

    [StringLength(8)]
    public string? HoraFechamentoTxt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataConferencia { get; set; }

    [StringLength(8)]
    public string? HoraConferenciaTxt { get; set; }

    [StringLength(255)]
    public string? UsuarioNomeAbertura { get; set; }

    [StringLength(255)]
    public string? UsuarioNomeFechamento { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? SaldoInicial { get; set; }

    public int? StatusControleCaixa { get; set; }

    public int? Empresa { get; set; }

    public int? Caixa { get; set; }

    public int? Funcionario { get; set; }

    public int? UsuarioAbertura { get; set; }

    public int? UsuarioFechamento { get; set; }

    public int? ControleTurno { get; set; }
}
