using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

[Table("Produto")]
public partial class Produto
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    [StringLength(60)]
    public string? Descricao { get; set; }

    public int? Empresa { get; set; }

    public bool? OfflineSync { get; set; }

    public int? TipoProduto { get; set; }

    [StringLength(60)]
    public string? CodigoBarras { get; set; }

    public string? Composicao { get; set; }

    public bool? UtilizaSabor { get; set; }

    public bool? UtilizaBalanca { get; set; }

    public bool? ProdutoSelecionado { get; set; }

    [StringLength(7)]
    public string? Codigo { get; set; }

    public int? Unidade { get; set; }
}
