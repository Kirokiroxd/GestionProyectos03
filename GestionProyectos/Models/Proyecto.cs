using System.ComponentModel.DataAnnotations;

namespace GestionProyectos.Models;

public class Proyecto
{
    public int ProyectoId { get; set; }

    [Required, StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Descripcion { get; set; }

    public DateTime FechaInicio { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
    public ICollection<Reunion> Reuniones { get; set; } = new List<Reunion>();
}