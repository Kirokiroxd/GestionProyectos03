using System.ComponentModel.DataAnnotations;

namespace GestionProyectos.Models;

public class Comentario
{
    public int ComentarioId { get; set; }

    [Required, StringLength(255)]
    public string Contenido { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }

    public int TareaId { get; set; }
    public Tarea? Tarea { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}