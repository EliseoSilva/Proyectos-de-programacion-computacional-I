using Microsoft.EntityFrameworkCore;

namespace WebApp.Models;

public class MyDbContext : DbContext
{
    public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
    {
    }

    public DbSet<Alumno> Alumnos { get; set; } = null!;
    public DbSet<Materia> Materias { get; set; } = null!;
    public DbSet<Docente> Docentes { get; set; } = null!;
    public DbSet<Periodo> Periodos { get; set; } = null!;
    public DbSet<Matricula> Matriculas { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Alumno>().HasKey(a => a.idAlumno);
        modelBuilder.Entity<Materia>().HasKey(m => m.idMateria);
        modelBuilder.Entity<Docente>(entity =>
        {
            entity.ToTable("docentes");
            entity.HasKey(d => d.idDocente);
            entity.Property(d => d.idDocente).HasColumnName("IdDocente").ValueGeneratedOnAdd();
            entity.Property(d => d.codigo).HasColumnType("char(10)").HasMaxLength(10).IsUnicode(false).IsFixedLength().IsRequired();
            entity.Property(d => d.nombre).HasColumnType("char(100)").HasMaxLength(100).IsUnicode(false).IsFixedLength().IsRequired();
            entity.Property(d => d.direccion).HasColumnType("char(150)").HasMaxLength(150).IsUnicode(false).IsFixedLength().IsRequired(false);
            entity.Property(d => d.telefono).HasColumnType("char(10)").HasMaxLength(10).IsUnicode(false).IsFixedLength().IsRequired(false);
            entity.Property(d => d.email).HasColumnType("char(100)").HasMaxLength(100).IsUnicode(false).IsFixedLength().IsRequired(false);
            entity.Property(d => d.escalafon).HasColumnType("char(25)").HasMaxLength(25).IsUnicode(false).IsFixedLength().IsRequired();
        });
        modelBuilder.Entity<Periodo>().HasKey(p => p.idPeriodo);
        modelBuilder.Entity<Matricula>().HasKey(m => m.idMatricula);
        modelBuilder.Entity<Periodo>().Property(p => p.fecha).HasColumnType("date");
        modelBuilder.Entity<Periodo>().Property(p => p.periodo).HasColumnType("char(25)");
        modelBuilder.Entity<Matricula>().Property(m => m.fecha).HasColumnType("date");

        modelBuilder.Entity<Matricula>()
            .HasOne(m => m.Alumno)
            .WithMany(a => a.Matriculas)
            .HasForeignKey(m => m.idAlumno)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Matricula>()
            .HasOne(m => m.Periodo)
            .WithMany(p => p.Matriculas)
            .HasForeignKey(m => m.idPeriodo)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
