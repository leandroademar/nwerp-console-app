using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

public partial class Pagamento
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    public long? ChavePagamento { get; set; }

    public int? StatusPagto { get; set; }

    public int? Empresa { get; set; }

    public int? Estabelecimento { get; set; }

    public int? Nfce { get; set; }

    public int? Nfe { get; set; }

    public long? ChavePagamentoUnico { get; set; }

    [StringLength(60)]
    public string? Descricao { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Data { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Dataemissaocp { get; set; }

    [StringLength(8)]
    public string? HoraTxt { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Valor { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Troco { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorCover { get; set; }

    public int? TipoPedido { get; set; }

    public int? Bandeira { get; set; }

    public string? ItensPagos { get; set; }

    public bool? Fechado { get; set; }

    public bool? DadosEnviados { get; set; }

    public bool? Cancelado { get; set; }

    [StringLength(200)]
    public string? ObservacaoPedido { get; set; }

    [Column("COO")]
    [StringLength(10)]
    public string? Coo { get; set; }

    [Column("CCF")]
    [StringLength(10)]
    public string? Ccf { get; set; }

    [Column("SerieECF")]
    [StringLength(30)]
    public string? SerieEcf { get; set; }

    [Column("Fiscal_ECF")]
    [StringLength(5)]
    public string? FiscalEcf { get; set; }

    public bool? CupomImpresso { get; set; }

    [StringLength(30)]
    public string? ProtocoloAutCartao { get; set; }

    [StringLength(80)]
    public string? ClienteNome { get; set; }

    [Column("ClienteCPF")]
    [StringLength(20)]
    public string? ClienteCpf { get; set; }

    [StringLength(20)]
    public string? ClienteTelefone { get; set; }

    [StringLength(255)]
    public string? FileNameTxtPaf { get; set; }

    [Column("CMV", TypeName = "decimal(19, 5)")]
    public decimal? Cmv { get; set; }

    public bool? NotaAvulsa { get; set; }

    public int? Mesa { get; set; }

    public int? ControleCartao { get; set; }

    public int? ControleMesa { get; set; }

    public int? ContaReceber { get; set; }

    public int? TipoPagamento { get; set; }

    public int? Funcionario { get; set; }

    public int? FuncionarioAutorizado { get; set; }

    public int? Sat { get; set; }

    [Column("CMVMonitorado", TypeName = "decimal(19, 5)")]
    public decimal? Cmvmonitorado { get; set; }

    [StringLength(30)]
    public string? NsuCartao { get; set; }

    public int? CupomDesconto { get; set; }

    public bool? IsStone { get; set; }

    [Column("CMVTotal", TypeName = "decimal(19, 5)")]
    public decimal? Cmvtotal { get; set; }

    [StringLength(255)]
    public string? IdPosStone { get; set; }
}
