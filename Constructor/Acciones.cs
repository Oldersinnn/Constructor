using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor
{
    class Acciones
    {
        public Acciones(string nombre, string carrera, string genero, string hobbie, int year, string curso, string escuela, bool activo)
        {
            Nombre = nombre;
            Carrera = carrera;
            Genero = genero;
            Hobbie = hobbie;
            Year = year;
            Curso = curso;
            Escuela = escuela;
            Activo = activo;
        }

        public string Nombre { get; set; }
        public string Carrera { get; set; }
        public string Genero { get; set; }
        public string Hobbie { get; set; }
        public int Year { get; set; }
        public string Curso { get; set; }

        public string Escuela { get; set; }
        public bool Activo { get; set; }


        public void Mostrar()
        {
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Carrera: {Carrera}");
            Console.WriteLine($"Genero: {Genero}");
            Console.WriteLine($"Hobbie: {Hobbie}");
            Console.WriteLine($"Año de Nacimiento: {Year}");
            Console.WriteLine($"Curso: {Curso}");
            Console.WriteLine($"Escuela: {Escuela}");
            Console.WriteLine($"Activo: {Activo}");
        }

    }
}
