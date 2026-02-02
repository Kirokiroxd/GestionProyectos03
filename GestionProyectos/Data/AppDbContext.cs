using Microsoft.EntityFrameworkCore;
using GestionProyectos.Models;

namespace GestionProyectos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Proyecto> Proyectos => Set<Proyecto>();
    public DbSet<Tarea> Tareas => Set<Tarea>();
    public DbSet<Comentario> Comentarios => Set<Comentario>();
    public DbSet<Reunion> Reuniones => Set<Reunion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Evita borrados en cascada accidentales (opcional pero recomendado)
        foreach (var fk in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}