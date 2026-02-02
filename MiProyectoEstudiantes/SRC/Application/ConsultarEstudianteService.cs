using MiProyectoEstudiantes.Core.Entities;
using MiProyectoEstudiantes.Application.Interfaces;
using System.Collections.Generic;
using MiProyectoEstudiantes.Infrastructure.Repositories;

namespace MiProyectoEstudiantes.Application
{
    public class ConsultarEstudianteService : IConsultarEstudiantes
    {
        private readonly EstudianteRepository _estudianteRepository;

        public ConsultarEstudianteService(EstudianteRepository estudianteRepository)
        {
            _estudianteRepository = estudianteRepository;
        }

        public List<Estudiante> ObtenerTodos()
        {
            return _estudianteRepository.ObtenerTodos();
        }
    }
}