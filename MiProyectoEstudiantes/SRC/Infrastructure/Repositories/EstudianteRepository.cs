using MiProyectoEstudiantes.Core.Entities;
using System.Collections.Generic;
using System.Linq;

namespace MiProyectoEstudiantes.Infrastructure.Repositories
{
    public class EstudianteRepository
    {
        private static readonly List<Estudiante> _estudiantes = new List<Estudiante>
        {
            new Estudiante { Nombre = "Juan Perez", Edad = 20, Carrera = "Ingeniería de Software", Cuatrimestre = 5, Matricula = "S-001" },
            new Estudiante { Nombre = "Maria Lopez", Edad = 22, Carrera = "Administración de Empresas", Cuatrimestre = 7, Matricula = "A-002" },
            new Estudiante { Nombre = "Carlos Sanchez", Edad = 19, Carrera = "Derecho", Cuatrimestre = 3, Matricula = "D-003" }
        };

        public List<Estudiante> ObtenerTodos()
        {
            return _estudiantes.ToList();
        }

        public void Agregar(Estudiante estudiante)
        {
            _estudiantes.Add(estudiante);
        }
    }
}
