using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

[Table("Pessoa")]
public partial class Pessoa
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    [Column("CNPJ_CPF")]
    [StringLength(20)]
    public string? CnpjCpf { get; set; }

    public int? TipoPessoa { get; set; }

    [StringLength(80)]
    public string? Nome { get; set; }

    [StringLength(80)]
    public string? Fantasia { get; set; }

    [StringLength(120)]
    public string? Logradouro { get; set; }

    [StringLength(120)]
    public string? Bairro { get; set; }

    [Column("CEP")]
    [StringLength(15)]
    public string? Cep { get; set; }

    [StringLength(200)]
    public string? Complemento { get; set; }

    [StringLength(15)]
    public string? Numero { get; set; }

    [Column("RG")]
    [StringLength(15)]
    public string? Rg { get; set; }

    [StringLength(20)]
    public string? TelefoneResidencial { get; set; }

    [StringLength(30)]
    public string? TelefoneComercial { get; set; }

    [StringLength(26)]
    public string? TelefoneCelular { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataCadastro { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Nascimento { get; set; }

    [StringLength(10)]
    public string? Passaporte { get; set; }

    [StringLength(120)]
    public string? Email { get; set; }

    [StringLength(100)]
    public string? Site { get; set; }

    [StringLength(15)]
    public string? Fax { get; set; }

    [StringLength(20)]
    public string? InscricaoEstadual { get; set; }

    public int? Sexo { get; set; }

    public int? Empresa { get; set; }

    public int? Cidade { get; set; }
}
