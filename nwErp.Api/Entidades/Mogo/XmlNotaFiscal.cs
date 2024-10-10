using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

[Table("XmlNotaFiscal")]
public partial class XmlNotaFiscal
{
    [Key]
    public int Id { get; set; }

    public int? CodNotaFiscal { get; set; }

    [Column("TipoXMLNF")]
    public int? TipoXmlnf { get; set; }

    [Column("XMLNF")]
    public string? Xmlnf { get; set; }

    [StringLength(200)]
    public string? LocalPathXml { get; set; }

    [Column("S3PathXml")]
    [StringLength(200)]
    public string? S3pathXml { get; set; }
}
