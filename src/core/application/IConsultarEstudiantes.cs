using Tarea3.Core.Entities;

namespace Tarea3.Core.Application
{
    public interface IConsultarEstudiantes
    {
        List<Estudiante> ObtenerTodos();
    }
}