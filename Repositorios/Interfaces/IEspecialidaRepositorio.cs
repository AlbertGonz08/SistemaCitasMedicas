using System.Collections.Generic;
using SistemaCitasMedicas.dominio;

namespace SistemaCitasMedicas.Repositorios.Interfaces
{
    public interface IEspecialidadRepositorio
    {
        void Guardar(Especialidad especialidad);
        Especialidad BuscarPorId(string id);
        List<Especialidad> Listar();
    }
}