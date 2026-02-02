using System.Collections.Generic;
using tarea2.core.entitie;
using tarea2.core.interfaces;

namespace tarea2.application
{
    public class EstudiantesService : consultar_estudiantes
    {
        public List<estudiantes> obtener_todos()
        {
            // For now, returning a hardcoded list of students.
            // In a real application, this would fetch data from a database or another source.
            return new List<estudiantes>
            {
                new estudiantes { nombre = "Juan Perez", edad = 20, carrera = "Ingeniería de Software", cuatrimestre = "7mo", matricula = "2021-001" },
                new estudiantes { nombre = "Ana Gomez", edad = 22, carrera = "Diseño Gráfico", cuatrimestre = "8vo", matricula = "2020-002" },
                new estudiantes { nombre = "Luis Rodriguez", edad = 19, carrera = "Medicina", cuatrimestre = "5to", matricula = "2022-003" }
            };
        }
    }
}