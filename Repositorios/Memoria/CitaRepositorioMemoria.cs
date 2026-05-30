using SistemaCitasMedicas.dominio;
using SistemaCitasMedicas.Repositorios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCitasMedicas.Repositorios.Memoria
{
    public class CitaRepositorioMemoria : ICitaRepositorio
    {
        private List<Cita> _citas = new List<Cita>();
        public void Guardar (Cita cita)
        {
            _citas.Add(cita);
        }
        public Cita BuscarPorId (string id)
        {
            return _citas.FirstOrDefault(c => c.Id == id);
        }
        public List<Cita> ListarPorPaciente(string pacienteId)
        {
            return _citas.Where(c => c.PacienteId == pacienteId).ToList();
        }
        public List<Cita> ListarPorMedico(string medicoId)
        {
            return _citas.Where(c => c.MedicoId == medicoId).ToList();
        }
        public List<Cita> ListarTodas()
        {
            return _citas;
        }

    }
}
