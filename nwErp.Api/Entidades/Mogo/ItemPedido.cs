using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

[Table("ItemPedido")]
public partial class ItemPedido
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Quantidade { get; set; }

    public int? SituacaoPreparo { get; set; }

    public int? StatusItem { get; set; }

    [Column("IdItemPedidoAPI")]
    public int? IdItemPedidoApi { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorUnitario { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorTotal { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorComAdicionais { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorPago { get; set; }

    public bool? ValorPromocional { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? QuantidadePaga { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Desconto { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Acrescimo { get; set; }

    public long? HoraInclusao { get; set; }

    public long? HoraEntrega { get; set; }

    public long? HoraAcerto { get; set; }

    [StringLength(4000)]
    public string? Observacao { get; set; }

    public long? ChaveMovimentacao { get; set; }

    public bool? ConsiderarSaborComValorMaior { get; set; }

    public bool? SincronizadoPaf { get; set; }

    public int? OrdemPaf { get; set; }

    public int? Empresa { get; set; }

    public int? Pedido { get; set; }

    public int? Produto { get; set; }

    public int? ItemPedidoCombo { get; set; }

    public bool? IsItemFidelidade { get; set; }

    [Column("IdStrItemPedidoAPI")]
    [StringLength(255)]
    public string? IdStrItemPedidoApi { get; set; }
}
