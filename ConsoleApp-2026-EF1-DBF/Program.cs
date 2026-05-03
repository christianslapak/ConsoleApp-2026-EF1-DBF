using ConsoleApp_2026_EF1_DBF;

Console.WriteLine("Entity Framework - Code First");

var context = new EscualaDBContext();

context.Alumnos.Add(new Alumno()
{
    Nombre = "Reynaldo",
    Apellido = "sietecase"
});

context.SaveChanges();

Console.WriteLine("Nuevo lumno ingresado");
