using SistemaCitasMedicas.dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCitasMedicas.Repositorios.Interfaces
{
    public interface ICitaRepositorio
    {
        void Guardar(Cita cita);
        Cita BuscarPorId(string id);
        List<Cita> ListarPorPaciente(string pacienteId);
        List<Cita> ListarPorMedico(string medicoID);
        List<Cita> ListarTodas();
    }
}
