using ConsoleApp_2026_EF1_DBF;

Console.WriteLine("Entity Framework - Code First");

var context = new EscuelaDBContext();

context.Alumnos.Add(new Alumno()
{
    Nombre = "Miriam",
    Apellido = "Myszne"
});

context.SaveChanges();

Console.WriteLine("Nuevo lumno ingresado");
