using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

public partial class PagamentoIten
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    public long? ChavePagamento { get; set; }

    public long? ChavePagamentoUnico { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Quantidade { get; set; }

    [StringLength(60)]
    public string? DescricaoProduto { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorUnitario { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorPago { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorCover { get; set; }

    public int? CodPagamento { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? CustoMedio { get; set; }

    public int? Empresa { get; set; }

    public int? Estabelecimento { get; set; }

    public int? ProdutoEstabelecimento { get; set; }

    public int? ItemPedido { get; set; }

    public int? ControleCaixa { get; set; }

    [Column("CMVTotal", TypeName = "decimal(19, 5)")]
    public decimal? Cmvtotal { get; set; }
}
