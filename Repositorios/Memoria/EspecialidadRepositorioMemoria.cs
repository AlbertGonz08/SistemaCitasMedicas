using System.Collections.Generic;
using System.Linq;
using SistemaCitasMedicas.dominio;
using SistemaCitasMedicas.Repositorios.Interfaces;

namespace SistemaCitasMedicas.Repositorios.Memoria
{
    public class EspecialidadRepositorioMemoria : IEspecialidadRepositorio
    {
        private List<Especialidad> _especialidades = new List<Especialidad>();

        public void Guardar(Especialidad especialidad)
        {
            _especialidades.Add(especialidad);
        }

        public Especialidad BuscarPorId(string id)
        {
            return _especialidades.FirstOrDefault(e => e.Id == id);
        }

        public List<Especialidad> Listar()
        {
            return _especialidades;
        }
    }
}