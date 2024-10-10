using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

[Table("ContasReceber")]
public partial class ContasReceber
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    [StringLength(255)]
    public string? Descricao { get; set; }

    [StringLength(10)]
    public string? Numero { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Emissao { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Vencimento { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? VencimentoReal { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataDeRecebimento { get; set; }

    public long? Hora { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Valor { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Saldo { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Desconto { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Acrescimo { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorCover { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Juro { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Multa { get; set; }

    [StringLength(120)]
    public string? Historico { get; set; }

    public int? QtdeParcelas { get; set; }

    public int? Bandeira { get; set; }

    [StringLength(20)]
    public string? UsuarioAutorizado { get; set; }

    [StringLength(80)]
    public string? ResponsavelCheque { get; set; }

    [StringLength(80)]
    public string? ContatoCheque { get; set; }

    [StringLength(20)]
    public string? TelefoneCheque { get; set; }

    [StringLength(20)]
    public string? RgCheque { get; set; }

    [StringLength(20)]
    public string? NumCheque { get; set; }

    [StringLength(80)]
    public string? Solicitante { get; set; }

    [StringLength(40)]
    public string? IdTransacaoWeePay { get; set; }

    [Column("NumeroNF")]
    [StringLength(15)]
    public string? NumeroNf { get; set; }

    [StringLength(250)]
    public string? LinkAnexo { get; set; }

    public int? Banco { get; set; }

    public int? CodContasReceberPai { get; set; }

    public bool? NotaAvulsa { get; set; }

    public bool? IsRecebimentoCtaRecPrazo { get; set; }

    public int? Empresa { get; set; }

    public int? TipoTitulo { get; set; }

    public int? Cliente { get; set; }

    public int? Conveniado { get; set; }

    public int? Pedido { get; set; }

    public int? TipoPagamento { get; set; }

    public int? ContaBancaria { get; set; }

    public int? ControleCaixa { get; set; }

    public int? Funcionario { get; set; }

    public int? Fatura { get; set; }

    public int? NotaFiscal { get; set; }

    public int? ControleCaixaFechamento { get; set; }

    public int? ContaPagar { get; set; }

    public int? PlanoDeContas { get; set; }

    [Column("NSU")]
    [StringLength(25)]
    public string? Nsu { get; set; }

    public bool? ContaAnaliticaPorSubCategoria { get; set; }

    public int? SaidaProduto { get; set; }

    public bool? Conferido { get; set; }

    [StringLength(500)]
    public string? TransactionId { get; set; }

    public int? RenegociacaoOrigem { get; set; }

    public int? RenegociacaoDestino { get; set; }

    [StringLength(255)]
    public string? ProtocoloAutCartao { get; set; }

    [StringLength(255)]
    public string? IdPosStone { get; set; }

    public bool? IsCreditoCarteira { get; set; }
}
