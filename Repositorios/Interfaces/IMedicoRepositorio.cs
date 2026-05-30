using SistemaCitasMedicas.dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCitasMedicas.Repositorios.Interfaces
{
    public interface IMedicoRepositorio
    {
        void Guardar(Medico medico);
        Medico BuscarPorId(string id);
        List<Medico> Listar();
    }
}
