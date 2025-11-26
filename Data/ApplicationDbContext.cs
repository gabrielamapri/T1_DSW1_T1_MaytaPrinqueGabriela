using Microsoft.EntityFrameworkCore;
using DSW1_T1_MAYTA_PRINQUE_GABRIELA.Models;

namespace DSW1_T1_MAYTA_PRINQUE_GABRIELA.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) {}

        public DbSet<Curso> Cursos { get; set; }
        public DbSet<NivelAcademico> NivelesAcademicos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<NivelAcademico>()
                .HasMany(n => n.Cursos)
                .WithOne(c => c.NivelAcademico)
                .HasForeignKey(c => c.NivelAcademicoId);

            // Seed data para NivelesAcademicos
            modelBuilder.Entity<NivelAcademico>().HasData(
                new NivelAcademico { NivelAcademicoId = 1, Descripcion = "Primer Ciclo", Orden = 1 },
                new NivelAcademico { NivelAcademicoId = 2, Descripcion = "Segundo Ciclo", Orden = 2 },
                new NivelAcademico { NivelAcademicoId = 3, Descripcion = "Tercer Ciclo", Orden = 3 },
                new NivelAcademico { NivelAcademicoId = 4, Descripcion = "Cuarto Ciclo", Orden = 4 }
            );

            // Seed data para Cursos
            modelBuilder.Entity<Curso>().HasData(
                new Curso { CursoId = 1, CodigoCurso = "MAT101", NombreCurso = "Matemática Básica", Creditos = 4, HorasSemanales = 6, NivelAcademicoId = 1 },
                new Curso { CursoId = 2, CodigoCurso = "PRG101", NombreCurso = "Programación I", Creditos = 5, HorasSemanales = 8, NivelAcademicoId = 1 },
                new Curso { CursoId = 3, CodigoCurso = "MAT201", NombreCurso = "Cálculo I", Creditos = 4, HorasSemanales = 6, NivelAcademicoId = 2 },
                new Curso { CursoId = 4, CodigoCurso = "PRG201", NombreCurso = "Programación II", Creditos = 5, HorasSemanales = 8, NivelAcademicoId = 2 },
                new Curso { CursoId = 5, CodigoCurso = "BD301", NombreCurso = "Base de Datos", Creditos = 4, HorasSemanales = 6, NivelAcademicoId = 3 },
                new Curso { CursoId = 6, CodigoCurso = "WEB301", NombreCurso = "Desarrollo Web", Creditos = 5, HorasSemanales = 8, NivelAcademicoId = 3 }
            );
        }
    }
}