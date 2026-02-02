using MiProyectoEstudiantes.Application.Interfaces;
using MiProyectoEstudiantes.Core.Entities;
using MiProyectoEstudiantes.Infrastructure.Repositories;

namespace MiProyectoEstudiantes.Application
{
    public class AgregarEstudianteService : IAgregarEstudiante
    {
        private readonly EstudianteRepository _estudianteRepository;

        public AgregarEstudianteService(EstudianteRepository estudianteRepository)
        {
            _estudianteRepository = estudianteRepository;
        }

        public void AgregarEstudiante(Estudiante estudiante)
        {
            _estudianteRepository.Agregar(estudiante);
        }
    }
}
