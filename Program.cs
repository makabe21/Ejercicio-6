using System;
using System.Collections.Generic;
using System.Linq;

class Estudiante
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public double Estatura { get; set; }
}

class Program
{
    static void Main()
    {
        // Crear lista de estudiantes
        List<Estudiante> estudiantes = new List<Estudiante>()
        {
            new Estudiante { Nombre = "Ana", Edad = 17, Estatura = 1.70 },
            new Estudiante { Nombre = "Luis", Edad = 18, Estatura = 1.60 },
            new Estudiante { Nombre = "María", Edad = 20, Estatura = 1.68 },
            new Estudiante { Nombre = "Carlos", Edad = 22, Estatura = 1.75 },
            new Estudiante { Nombre = "Lucía", Edad = 16, Estatura = 1.80 }
        };

        // Consulta LINQ para filtrar mayores de edad y con estatura > 1.65
        var filtrados = from e in estudiantes
                        where e.Edad >= 18 && e.Estatura > 1.65
                        select e;

        Console.WriteLine("Estudiantes mayores de edad y con estatura > 1.65m:");
        foreach (var estudiante in filtrados)
        {
            Console.WriteLine($"{estudiante.Nombre} - Edad: {estudiante.Edad}, Estatura: {estudiante.Estatura}m");
        }
    }
}
