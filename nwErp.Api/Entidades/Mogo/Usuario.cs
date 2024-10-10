using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

[Table("Usuario")]
public partial class Usuario
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    public bool? OfflineSync { get; set; }

    [StringLength(60)]
    public string? Login { get; set; }

    [StringLength(60)]
    public string? Senha { get; set; }

    public int? Acesso { get; set; }

    [StringLength(60)]
    public string? CodigoUsuario { get; set; }

    [StringLength(250)]
    public string? Email { get; set; }

    public bool? BloquearAcessoBoletos { get; set; }

    [StringLength(250)]
    public string? TokenFirebase { get; set; }

    public int? Empresa { get; set; }

    public int? IdPainel { get; set; }

    public int? HorarioAcesso { get; set; }
}
