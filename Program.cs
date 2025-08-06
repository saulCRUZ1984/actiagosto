using actiagosto.clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace actiagosto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Empleado empleado = new Empleado(1, "0951516756", "saul ", "cruz martinez", 27, "Centavo", "Polifuncional", 1900.00m);
            Console.WriteLine("ID :" + empleado.Id);
            Console.WriteLine("Cédula :" + empleado.Cedula);
            Console.WriteLine("Nombres :" + empleado.Nombres);
            Console.WriteLine("Apellidos :" + empleado.Apellidos);
            Console.WriteLine("Edad :" + empleado.Edad);
            Console.WriteLine("Color :" + empleado.Color);
            Console.WriteLine("Cargo :" + empleado.Cargo);
            Console.WriteLine("Salario :" + empleado.Salario);
            Console.WriteLine();
            Console.ReadKey();

            Estudiante estudiante = new Estudiante(2, "0951516756", "saul", "cruz martinez", 29, "Blanco", "Desarrollo de Software", 3.4m);
            Console.WriteLine("ID :" + estudiante.Id);
            Console.WriteLine("Cédula :" + estudiante.Cedula);
            Console.WriteLine("Nombres :" + estudiante.Nombres);
            Console.WriteLine("Apellidos :" + estudiante.Apellidos);
            Console.WriteLine("Edad :" + estudiante.Edad);
            Console.WriteLine("Color :" + estudiante.Color);
            Console.WriteLine("Carrera :" + estudiante.Carrera);
        }
    }
}
