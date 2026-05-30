using SistemaCitasMedicas.dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCitasMedicas.Repositorios.Interfaces
{
    public interface IPacienteRepositorio
    {
        void Guardar(Paciente paciente);
        Paciente BuscarPorId(string id);
        List<Paciente> Listar();
    }
}
