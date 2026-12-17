using MatriculaWebCSharp.Models;
using Microsoft.EntityFrameworkCore;

namespace MatriculaWebCSharp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<Curso> Cursos => Set<Curso>();
    public DbSet<Matricula> Matriculas => Set<Matricula>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Estudiante>().HasIndex(e => e.Dni).IsUnique();
        modelBuilder.Entity<Curso>().HasIndex(c => c.Codigo).IsUnique();
        modelBuilder.Entity<Matricula>()
            .HasIndex(m => new { m.EstudianteId, m.CursoId }).IsUnique();
        modelBuilder.Entity<Matricula>()
            .HasOne(m => m.Estudiante).WithMany(e => e.Matriculas)
            .HasForeignKey(m => m.EstudianteId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Matricula>()
            .HasOne(m => m.Curso).WithMany(c => c.Matriculas)
            .HasForeignKey(m => m.CursoId).OnDelete(DeleteBehavior.Restrict);
    }
}
