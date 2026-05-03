using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp_2026_EF1_DBF
{
    internal class EscuelaDBContext:DbContext
    {
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Curso> Cursos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        { optionsBuilder.UseSqlServer(@"Server=A-PROFH-360;Database=202601-Escuela1;Trusted_Connection=True;Trust Server Certificate=true"); }
    }
}
