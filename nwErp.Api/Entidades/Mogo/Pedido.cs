using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;


[Table("Pedido")]
public partial class Pedido
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    public int? StatusPedido { get; set; }

    [StringLength(13)]
    public string? NumeroPedido { get; set; }

    public int? Empresa { get; set; }

    public int? Mesa { get; set; }

    public int? ControleCartao { get; set; }

    public bool? OfflineSync { get; set; }

    [StringLength(255)]
    public string? IdPedRemoteDevice { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataPedido { get; set; }

    [StringLength(8)]
    public string? HoraPedidoTxt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataEntrega { get; set; }

    [StringLength(8)]
    public string? HoraEntregaTxt { get; set; }

    [StringLength(8)]
    public string? HoraSaidaEntregadorTxt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataSaidaEntregador { get; set; }

    public long? HoraInclusao { get; set; }

    [StringLength(8)]
    public string? HoraInclusaoTxt { get; set; }

    public long? HoraAcerto { get; set; }

    public int? CodigoSessaoMesa { get; set; }

    public int? TipoPedido { get; set; }

    [StringLength(80)]
    public string? NomeCliente { get; set; }

    [StringLength(120)]
    public string? Logradouro { get; set; }

    [StringLength(120)]
    public string? Bairro { get; set; }

    [StringLength(20)]
    public string? Numero { get; set; }

    [StringLength(120)]
    public string? Complemento { get; set; }

    public string? ObservacaoEntrega { get; set; }

    public string? ObservacaoPedido { get; set; }

    [StringLength(26)]
    public string? TelefoneCliente { get; set; }

    [StringLength(26)]
    public string? CelularCliente { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorTotal { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorPago { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Desconto { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Acrescimo { get; set; }

    public int? StatusEntrega { get; set; }

    public bool? EmProgresso { get; set; }

    public bool? Impresso { get; set; }

    public bool? ImpressoProducao { get; set; }

    [StringLength(255)]
    public string? CodSessaoUsuario { get; set; }

    public bool? EmPagamento { get; set; }

    public int? CodObsEntrega { get; set; }

    public int? CodTipoPagamento { get; set; }

    [StringLength(25)]
    public string? FormaPagtoDelivery { get; set; }

    public int? CodBandeiraCartaoDelivery { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? TrocoDelivery { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? PercentualDesconto { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ReaisDesconto { get; set; }

    public int? OrigemDesconto { get; set; }

    public bool? IsIfood { get; set; }

    public bool? IsAiqfome { get; set; }

    public bool? IsMultiPedidos { get; set; }

    public bool? VemBuscar { get; set; }

    public bool? PrePago { get; set; }

    [StringLength(10)]
    public string? Senha { get; set; }

    [StringLength(100)]
    public string? NomeLoja { get; set; }

    public bool? IsDelivery { get; set; }

    public int? OrigemPedido { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? TaxaEntregador { get; set; }

    public int? IdPedidoApi { get; set; }

    [Column("ReferenceIFood")]
    [StringLength(255)]
    public string? ReferenceIfood { get; set; }

    [StringLength(255)]
    public string? ReferenceAiqfome { get; set; }

    [StringLength(255)]
    public string? ReferenceMultiPedidos { get; set; }

    [StringLength(255)]
    public string? ReferenceCeofood { get; set; }

    [StringLength(255)]
    public string? ReferenceNeemo { get; set; }

    public int? ReferenceMogoMenu { get; set; }

    [StringLength(255)]
    public string? ReferenceFoodyDelivery { get; set; }

    public int? IdIntegracao { get; set; }

    public int? Pontos { get; set; }

    [Column("ShortReferenceIFood")]
    [StringLength(255)]
    public string? ShortReferenceIfood { get; set; }

    [Column("DisplayIdIFood")]
    [StringLength(255)]
    public string? DisplayIdIfood { get; set; }

    [StringLength(255)]
    public string? DisplayIdNeemo { get; set; }

    [StringLength(255)]
    public string? Posicao { get; set; }

    [StringLength(255)]
    public string? ObservacaoDelivery { get; set; }

    [StringLength(255)]
    public string? NomeBandeira { get; set; }

    public int? Estabelecimento { get; set; }

    public int? ControleMesa { get; set; }

    public int? Vendedor { get; set; }

    public int? Cliente { get; set; }

    public int? Entregador { get; set; }

    public int? ControleTurno { get; set; }

    public int? CupomDescontoDelivery { get; set; }

    [StringLength(255)]
    public string? ReferenceDeliveryDireto { get; set; }

    [StringLength(255)]
    public string? DisplayIdDeliveryDireto { get; set; }

    public int? StatusSenha { get; set; }

    [StringLength(100)]
    public string? TicksSenha { get; set; }

    [Column("ReferenceAnotaAI")]
    [StringLength(255)]
    public string? ReferenceAnotaAi { get; set; }

    [Column("ShortReferenceAnotaAI")]
    [StringLength(255)]
    public string? ShortReferenceAnotaAi { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorDescontoLojaIfood { get; set; }

    [StringLength(255)]
    public string? PickupCode { get; set; }

    [StringLength(255)]
    public string? LatitudeEntrega { get; set; }

    [StringLength(255)]
    public string? LongitudeEntrega { get; set; }

    [StringLength(255)]
    public string? ReferenceOpenDelivery { get; set; }

    [StringLength(255)]
    public string? ReferenceBemarke { get; set; }

    [StringLength(255)]
    public string? ShortReferenceOpenDelivery { get; set; }

    [Column("ACK")]
    public bool? Ack { get; set; }

    [StringLength(255)]
    public string? Ip { get; set; }

    [StringLength(255)]
    public string? Platform { get; set; }

    [Column("IFoodFull")]
    public bool? IfoodFull { get; set; }

    [StringLength(255)]
    public string? ReferenceAbrahao { get; set; }

    public bool? TotemPraLevar { get; set; }

    [StringLength(25)]
    public string? ProtocoloAutCartao { get; set; }

    [StringLength(255)]
    public string? IdPosStone { get; set; }
}
