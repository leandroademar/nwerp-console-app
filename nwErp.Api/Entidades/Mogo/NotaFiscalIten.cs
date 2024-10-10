using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

public partial class NotaFiscalIten
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Data { get; set; }

    [StringLength(8)]
    public string? HoraTxt { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ImpostosEstaduais { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ImpostosFederais { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ImpostosMunicipais { get; set; }

    [Column("CProd")]
    public int? Cprod { get; set; }

    [Column("CProd64")]
    public long? Cprod64 { get; set; }

    [Column("XProd")]
    [StringLength(120)]
    public string? Xprod { get; set; }

    [Column("NCM")]
    [StringLength(20)]
    public string? Ncm { get; set; }

    [Column("CodCFOP")]
    [StringLength(4)]
    public string? CodCfop { get; set; }

    [Column("UCom")]
    [StringLength(3)]
    public string? Ucom { get; set; }

    [Column("QCom", TypeName = "decimal(19, 5)")]
    public decimal? Qcom { get; set; }

    [Column("VUnCom", TypeName = "decimal(19, 5)")]
    public decimal? VunCom { get; set; }

    [Column("VDesc", TypeName = "decimal(19, 5)")]
    public decimal? Vdesc { get; set; }

    [Column("UTrib")]
    [StringLength(255)]
    public string? Utrib { get; set; }

    [Column("QTrib", TypeName = "decimal(19, 5)")]
    public decimal? Qtrib { get; set; }

    [Column("VUnTrib", TypeName = "decimal(19, 5)")]
    public decimal? VunTrib { get; set; }

    [Column("CEAN")]
    [StringLength(20)]
    public string? Cean { get; set; }

    public bool? IndTot { get; set; }

    [Column("CST")]
    [StringLength(2)]
    public string? Cst { get; set; }

    [StringLength(100)]
    public string? Orig { get; set; }

    [Column("vBC", TypeName = "decimal(19, 5)")]
    public decimal? VBc { get; set; }

    [Column("pICMS", TypeName = "decimal(19, 5)")]
    public decimal? PIcms { get; set; }

    [Column("vICMSOp", TypeName = "decimal(19, 5)")]
    public decimal? VIcmsop { get; set; }

    [Column("pDif", TypeName = "decimal(19, 5)")]
    public decimal? PDif { get; set; }

    [Column("vICMSDif", TypeName = "decimal(19, 5)")]
    public decimal? VIcmsdif { get; set; }

    [Column("vICMS", TypeName = "decimal(19, 5)")]
    public decimal? VIcms { get; set; }

    [Column("pMVAST", TypeName = "decimal(19, 5)")]
    public decimal? PMvast { get; set; }

    [Column("pRedBC", TypeName = "decimal(19, 5)")]
    public decimal? PRedBc { get; set; }

    [Column("vBCST", TypeName = "decimal(19, 5)")]
    public decimal? VBcst { get; set; }

    [Column("pICMSST", TypeName = "decimal(19, 5)")]
    public decimal? PIcmsst { get; set; }

    [Column("vICMSST", TypeName = "decimal(19, 5)")]
    public decimal? VIcmsst { get; set; }

    [Column("vICMSDeson", TypeName = "decimal(19, 5)")]
    public decimal? VIcmsdeson { get; set; }

    [Column("vBCSTDest", TypeName = "decimal(19, 5)")]
    public decimal? VBcstdest { get; set; }

    [Column("vBCSTRet", TypeName = "decimal(19, 5)")]
    public decimal? VBcstret { get; set; }

    [Column("vICMSSTRet", TypeName = "decimal(19, 5)")]
    public decimal? VIcmsstret { get; set; }

    [Column("vICMSSTDest", TypeName = "decimal(19, 5)")]
    public decimal? VIcmsstdest { get; set; }

    [Column("UFST")]
    [StringLength(2)]
    public string? Ufst { get; set; }

    [Column("CSOSN")]
    [StringLength(20)]
    public string? Csosn { get; set; }

    [Column("vCredICMSSN", TypeName = "decimal(19, 5)")]
    public decimal? VCredIcmssn { get; set; }

    [Column("pCredSN", TypeName = "decimal(19, 5)")]
    public decimal? PCredSn { get; set; }

    [Column("modBCST")]
    [StringLength(100)]
    public string? ModBcst { get; set; }

    [Column("modBC")]
    [StringLength(100)]
    public string? ModBc { get; set; }

    [Column("CstPIS")]
    [StringLength(2)]
    public string? CstPis { get; set; }

    [StringLength(30)]
    public string? TipoPis { get; set; }

    [Column("BaseCalculoPIS", TypeName = "decimal(19, 5)")]
    public decimal? BaseCalculoPis { get; set; }

    [Column("AliquotaPIS", TypeName = "decimal(19, 5)")]
    public decimal? AliquotaPis { get; set; }

    [Column("ValorPIS", TypeName = "decimal(19, 5)")]
    public decimal? ValorPis { get; set; }

    [Column("TipoPisST")]
    [StringLength(30)]
    public string? TipoPisSt { get; set; }

    [Column("BaseCalculoPisST", TypeName = "decimal(19, 5)")]
    public decimal? BaseCalculoPisSt { get; set; }

    [Column("AliquotaPisST", TypeName = "decimal(19, 5)")]
    public decimal? AliquotaPisSt { get; set; }

    [Column("ValorPisST", TypeName = "decimal(19, 5)")]
    public decimal? ValorPisSt { get; set; }

    [Column("CSTCofins")]
    [StringLength(2)]
    public string? Cstcofins { get; set; }

    [StringLength(30)]
    public string? TipoCofins { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? BaseCalculoCofins { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? AliquotaCofins { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorCofins { get; set; }

    [Column("TipoCofinsST")]
    [StringLength(30)]
    public string? TipoCofinsSt { get; set; }

    [Column("BaseCalculoCofinsST", TypeName = "decimal(19, 5)")]
    public decimal? BaseCalculoCofinsSt { get; set; }

    [Column("AliquotaCofinsST", TypeName = "decimal(19, 5)")]
    public decimal? AliquotaCofinsSt { get; set; }

    [Column("ValorCofinsST", TypeName = "decimal(19, 5)")]
    public decimal? ValorCofinsSt { get; set; }

    [Column("CSTIPI")]
    [StringLength(2)]
    public string? Cstipi { get; set; }

    [Column("BaseCalculoIPI", TypeName = "decimal(19, 5)")]
    public decimal? BaseCalculoIpi { get; set; }

    [Column("AliquotaIPI", TypeName = "decimal(19, 5)")]
    public decimal? AliquotaIpi { get; set; }

    [Column("ValorIPI", TypeName = "decimal(19, 5)")]
    public decimal? ValorIpi { get; set; }

    public int? Empresa { get; set; }

    public int? Estabelecimento { get; set; }

    public int? Nota { get; set; }

    [Column("ProdCFOP")]
    public int? ProdCfop { get; set; }

    [Column("VOutro", TypeName = "decimal(19, 5)")]
    public decimal? Voutro { get; set; }

    public bool? BaseCalculoSemDesconto { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? AliquotaIcmsDestino { get; set; }

    [Column("CEST")]
    [StringLength(20)]
    public string? Cest { get; set; }

    [Column("VUnPauta", TypeName = "decimal(19, 5)")]
    public decimal? VunPauta { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? PercDevol { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? IpiDevol { get; set; }

    [Column("NItem")]
    [StringLength(255)]
    public string? Nitem { get; set; }
}
