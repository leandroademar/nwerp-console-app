using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

[Table("NotaFiscal")]
public partial class NotaFiscal
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    [Column("StatusNF")]
    public int? StatusNf { get; set; }

    [Column("NumeroNF")]
    [StringLength(12)]
    public string? NumeroNf { get; set; }

    [Column("SerieNF")]
    [StringLength(3)]
    public string? SerieNf { get; set; }

    public int? Modelo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataEmissao { get; set; }

    [StringLength(8)]
    public string? HoraEmissaoTxt { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Valor { get; set; }

    [StringLength(100)]
    public string? ClienteNome { get; set; }

    [Column("ClienteCPF")]
    [StringLength(50)]
    public string? ClienteCpf { get; set; }

    [StringLength(25)]
    public string? UsuarioEmitente { get; set; }

    public int? CodFuncionarioEmitente { get; set; }

    [StringLength(50)]
    public string? Chave { get; set; }

    [StringLength(50)]
    public string? ChaveReferenciada { get; set; }

    [StringLength(40)]
    public string? Protocolo { get; set; }

    [Column("ProtocoloCCe")]
    [StringLength(40)]
    public string? ProtocoloCce { get; set; }

    [StringLength(40)]
    public string? Recibo { get; set; }

    public bool? Enviada { get; set; }

    public bool? Inutilizada { get; set; }

    public bool? Contingencia { get; set; }

    public bool? AmbienteHomologacao { get; set; }

    public bool? PendenteRetorno { get; set; }

    public int? TentativasProcessamento { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataCancelamento { get; set; }

    [StringLength(8)]
    public string? HoraCancelamentoTxt { get; set; }

    [StringLength(255)]
    public string? Justificativa { get; set; }

    [StringLength(1000)]
    public string? MensagemRetorno { get; set; }

    [StringLength(4)]
    public string? CodigoStatus { get; set; }

    public long? ChavePagamento { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UltimoProcessamento { get; set; }

    [StringLength(8)]
    public string? HoraUltimoProcessamentoTxt { get; set; }

    public int? FormaEmissao { get; set; }

    public int? NumSeqEvento { get; set; }

    public string? Correcao { get; set; }

    [Column("XMLRetornoCCe")]
    public string? XmlretornoCce { get; set; }

    [Column("XMLCCe")]
    public string? Xmlcce { get; set; }

    public int? NumeroNotaReferenciada { get; set; }

    public int? SerieNotaReferenciada { get; set; }

    public int? ModeloNotaEntradaReferenciada { get; set; }

    [Column("DataEmissaoNFReferenciada", TypeName = "datetime")]
    public DateTime? DataEmissaoNfreferenciada { get; set; }

    public string? ObservacaoNotaReferenciada { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ImpostosEstaduais { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ImpostosFederais { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ImpostosMunicipais { get; set; }

    [Column("VFrete", TypeName = "decimal(19, 5)")]
    public decimal? Vfrete { get; set; }

    public bool? AtualizaForcado { get; set; }

    public int? Finalidade { get; set; }

    public int? TipoDestino { get; set; }

    public int? TipoNota { get; set; }

    public int? Empresa { get; set; }

    public int? Estabelecimento { get; set; }

    public int? Cliente { get; set; }

    public int? ClienteConvenio { get; set; }

    public int? UsuarioCancelamento { get; set; }

    public int? FornecedorReferenciado { get; set; }

    [Column("EntradaNotaXML")]
    public int? EntradaNotaXml { get; set; }

    public bool? ImportouContasReceber { get; set; }

    public int? TipoOrigemMercadoria { get; set; }

    public int? CodTipoPagamento { get; set; }

    public int? CodBandeira { get; set; }

    [Column("VDesc", TypeName = "decimal(19, 5)")]
    public decimal? Vdesc { get; set; }

    [Column("VOutro", TypeName = "decimal(19, 5)")]
    public decimal? Voutro { get; set; }

    public int? IdNotaEstorno { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataSaidaEntrada { get; set; }

    [StringLength(8)]
    public string? HoraSaidaEntradaTxt { get; set; }

    [StringLength(255)]
    public string? ClienteMunicipio { get; set; }

    [StringLength(255)]
    public string? ClienteLogradouro { get; set; }

    [StringLength(255)]
    public string? ClienteNumero { get; set; }

    [StringLength(255)]
    public string? ClienteBairro { get; set; }

    [Column("IND_FRT")]
    [StringLength(255)]
    public string? IndFrt { get; set; }

    public int? IndicadorPresenca { get; set; }

    public bool? SemInfoPag { get; set; }
}
