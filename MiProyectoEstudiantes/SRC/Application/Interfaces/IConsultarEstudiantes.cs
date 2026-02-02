using MiProyectoEstudiantes.Core.Entities;
using System.Collections.Generic;

namespace MiProyectoEstudiantes.Application.Interfaces
{
    public interface IConsultarEstudiantes
    {
        List<Estudiante> ObtenerTodos();
    }
}