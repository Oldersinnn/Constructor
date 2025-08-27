using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Escribe el nombre");
            string nombre = Console.ReadLine();
            Console.WriteLine("Escribe la carrera");
            string carrera = Console.ReadLine();
            Console.WriteLine("Escribe el genero");
            string genero = Console.ReadLine();
            Console.WriteLine("Escribe el hobbie");
            string hobbie = Console.ReadLine();
            Console.WriteLine("Escribe el año de nacimiento");
            int year = int.Parse(Console.ReadLine());
            Console.WriteLine("Escribe el curso");
            string curso = Console.ReadLine();
            Console.WriteLine("Escribe la escuela");
            string escuela = Console.ReadLine();
            Console.WriteLine("Esta activo?");
            bool activo = bool.Parse(Console.ReadLine());
            

            Acciones accion = new Acciones(nombre, carrera, genero, hobbie, year, curso, escuela, activo);
            accion.Mostrar();
        }
    }
}
