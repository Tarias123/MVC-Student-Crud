using Microsoft.EntityFrameworkCore;
using Mvc_Ejemplo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mvc_Ejemplo.Infrastructure.Contex
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Cursos> Cursos { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Cursos>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).HasMaxLength(100);
                entity.Property(e => e.Descripcion).HasMaxLength(500);
                entity.Property(e => e.FechaInicio);
                entity.Property(e => e.FechaFin);
            });

            modelBuilder.Entity<Student>()
                .HasMany(s => s.Curso)
                .WithMany(c => c.Students)
                .UsingEntity<Dictionary<string, object>>(
                   "Student_Curso",
                   j => j.HasOne<Cursos>()
                   .WithMany()
                   .HasForeignKey("CursoId")

                   .HasConstraintName("Fk_StudentCurso_Cursos_CursoId")
                   .OnDelete(DeleteBehavior.Cascade),

                   j => j.HasOne<Student>()
                   .WithMany()
                   .HasForeignKey("StudentId")
                   .HasConstraintName("Fk_StudentCurso_Students_StudentId")
                   .OnDelete(DeleteBehavior.ClientCascade)

                );


        }
    }
}
