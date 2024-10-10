using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nw.erp.Domain.Providers.Mogo.Entidades;

[Table("ControleTurno")]
public partial class ControleTurno
{
    [Key]
    public int Id { get; set; }

    public bool? Ativo { get; set; }

    public int? IdMaster { get; set; }

    public int? IdSlave { get; set; }

    public long? HoraInicio { get; set; }

    public long? HoraTermino { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataInicio { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataTermino { get; set; }

    public int? StatusControleTurno { get; set; }

    public int? Empresa { get; set; }

    public int? Estabelecimento { get; set; }

    public int? TurnoTrabalho { get; set; }
}
