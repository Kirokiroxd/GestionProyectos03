using System.ComponentModel.DataAnnotations;

namespace GestionProyectos.Models;

public class Reunion
{
    public int ReunionId { get; set; }

    [Required, StringLength(120)]
    public string Tema { get; set; } = string.Empty;

    public DateTime FechaHora { get; set; }

    [StringLength(120)]
    public string? Lugar { get; set; }

    public int ProyectoId { get; set; }
    public Proyecto? Proyecto { get; set; }
}