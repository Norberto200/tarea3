using Tarea3.Core.Entities;

namespace Tarea3.Core.Application
{
    public class ConsultarEstudiantes : IConsultarEstudiantes
    {
        public List<Estudiante> ObtenerTodos()
        {
            // For now, we will return a hardcoded list of students.
            // In a real application, this would fetch data from a database.
            return new List<Estudiante>
            {
                new Estudiante { Id = 1, Nombre = "Juan", Edad = 20, Carrera = "Software Engineering", Cuatrimestre = 8, Matricula = "2021-0001" },
                new Estudiante { Id = 2, Nombre = "Maria", Edad = 22, Carrera = "Medicine", Cuatrimestre = 10, Matricula = "2019-0002" },
                new Estudiante { Id = 3, Nombre = "Pedro", Edad = 21, Carrera = "Law", Cuatrimestre = 9, Matricula = "2020-0003" }
            };
        }
    }
}
