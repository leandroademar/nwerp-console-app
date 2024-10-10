using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

[Table("Cliente")]
public partial class Cliente
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    [StringLength(80)]
    public string? RazaoSocial { get; set; }

    [StringLength(80)]
    public string? Nome { get; set; }

    [StringLength(26)]
    public string? TelefoneCelular { get; set; }

    public bool? OfflineSync { get; set; }

    [Column("TipoIEDestinatario")]
    public int? TipoIedestinatario { get; set; }

    [StringLength(150)]
    public string? ProfilePicture { get; set; }

    [StringLength(60)]
    public string? Senha { get; set; }

    [StringLength(30)]
    public string? ProviderKeyGoogle { get; set; }

    [StringLength(30)]
    public string? ProviderKeyFacebook { get; set; }

    [StringLength(250)]
    public string? TokenFirebase { get; set; }

    [StringLength(80)]
    public string? Contato { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataCadastroCli { get; set; }

    public int? ConsumidorFinal { get; set; }

    [Column("IsST_DIFAL")]
    public bool? IsStDifal { get; set; }

    [Column("LimiteCreditoTituloAPrazo", TypeName = "decimal(19, 5)")]
    public decimal? LimiteCreditoTituloAprazo { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? LimiteCreditoComandaCartao { get; set; }

    public int? CodObsEntrega { get; set; }

    public string? ObservacaoDelivery { get; set; }

    public string? ObservacaoCli { get; set; }

    public string? ObservacoesCliente { get; set; }

    public int? CodigoExterno { get; set; }

    public bool? Restricao { get; set; }

    public int? RestricaoMotivo { get; set; }

    [StringLength(120)]
    public string? RestricaoNota { get; set; }

    public bool? EnviaEmailsCartaoFidelidade { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? ValorNotificaCartaoFidelidade { get; set; }

    [StringLength(80)]
    public string? Autorizado1 { get; set; }

    [StringLength(80)]
    public string? Autorizado2 { get; set; }

    [StringLength(80)]
    public string? Autorizado3 { get; set; }

    public int? CodClienteIntegracao { get; set; }

    [Column("CodClienteIFood")]
    [StringLength(255)]
    public string? CodClienteIfood { get; set; }

    [StringLength(255)]
    public string? MotivoInativado { get; set; }

    public bool? UtilizaVendaBalcao { get; set; }

    public bool? UtilizaVendaComanda { get; set; }

    public bool? UtilizaVendaMesa { get; set; }

    public bool? UtilizaVendaDelivery { get; set; }

    [StringLength(40)]
    public string? IdClienteWeepay { get; set; }

    [StringLength(40)]
    public string? IdClienteCeofood { get; set; }

    public int? IdClienteNeemo { get; set; }

    public int? IdCliMultiP { get; set; }

    public bool? NaoUtilizaProgramaFidelidade { get; set; }

    public int? Empresa { get; set; }

    public int? Pessoa { get; set; }

    public int? CartaoEmpresa { get; set; }

    public int? Convenio { get; set; }

    public int? Segmento { get; set; }

    public int? Representante { get; set; }

    public int? IdClienteDeliveryDireto { get; set; }

    public int? TipoCliente { get; set; }

    public int? PontosOffline { get; set; }

    public bool? UtilizaProgramaFidelidade { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? LimiteCreditoComandaFidelidade { get; set; }

    [StringLength(255)]
    public string? CodClienteAiqfome { get; set; }

    public bool? IgnoraCadastroFidelidade { get; set; }

    [Column("IdClienteAnotaAI")]
    [StringLength(255)]
    public string? IdClienteAnotaAi { get; set; }

    [StringLength(300)]
    public string? ComoConheceu { get; set; }

    public bool? SincronizadoPagarMe { get; set; }

    [StringLength(255)]
    public string? IdClienteBemark { get; set; }

    [StringLength(255)]
    public string? IdClienteOpenDelivery { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Latitude { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Longitude { get; set; }

    [Column(TypeName = "decimal(19, 5)")]
    public decimal? Raio { get; set; }

    [StringLength(50)]
    public string? ChaveReferenciada { get; set; }

    public bool? InscritoCampanhasFideliza { get; set; }

    public bool? NotificarPontuacaoFideliza { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataUltimaInativacao { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataCadastroFideliza { get; set; }

    [StringLength(255)]
    public string? OrigemCadastro { get; set; }

    public int? PontosAtuaisFideliza { get; set; }

    public int? PontosUtilizadosFideliza { get; set; }
}
