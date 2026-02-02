using System.ComponentModel.DataAnnotations;

namespace GestionProyectos.Models;

public class Usuario
{
    public int UsuarioId { get; set; }

    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime FechaRegistro { get; set; }

    public ICollection<Proyecto> Proyectos { get; set; } = new List<Proyecto>();
    public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
}