using System;
using System.Collections.Generic;
using Tarea3.Core.Application;
using Tarea3.Core.Entities;

namespace Tarea3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Listado de Estudiantes:");

            IConsultarEstudiantes consultarEstudiantes = new ConsultarEstudiantes();
            List<Estudiante> estudiantes = consultarEstudiantes.ObtenerTodos();

            if (estudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
            }
            else
            {
                foreach (var estudiante in estudiantes)
                {
                    Console.WriteLine($"ID: {estudiante.Id}");
                    Console.WriteLine($"Nombre: {estudiante.Nombre}");
                    Console.WriteLine($"Edad: {estudiante.Edad}");
                    Console.WriteLine($"Carrera: {estudiante.Carrera}");
                    Console.WriteLine($"Cuatrimestre: {estudiante.Cuatrimestre}");
                    Console.WriteLine($"Matricula: {estudiante.Matricula}");
                    Console.WriteLine("--------------------");
                }
            }

            // Keep the console open until a key is pressed
            Console.WriteLine("Presiona cualquier tecla para salir.");
            Console.ReadKey();
        }
    }
}
