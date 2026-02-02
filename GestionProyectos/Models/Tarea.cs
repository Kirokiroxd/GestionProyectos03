using System.ComponentModel.DataAnnotations;

namespace GestionProyectos.Models;

public class Tarea
{
    public int TareaId { get; set; }

    [Required, StringLength(120)]
    public string Titulo { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Estado { get; set; } = "Pendiente";

    public DateTime? FechaVencimiento { get; set; }

    public int ProyectoId { get; set; }
    public Proyecto? Proyecto { get; set; }

    public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
}