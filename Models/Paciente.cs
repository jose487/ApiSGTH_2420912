using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("sgth_2420912")]
public class Paciente
{
    [Key]
    public string IdPaciente { get; set; }

    public string NombrePaciente { get; set; }

    public int NivelGravedad { get; set; }

    public string Estado { get; set; }

    public string MedicoResponsable { get; set; }

    public DateTime FechaIngreso { get; set; }
}