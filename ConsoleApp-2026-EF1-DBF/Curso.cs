using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp_2026_EF1_DBF
{
    internal class Curso
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public bool Anual { get; set; } = false;

        public int Horas { get; set; }
    }
}
