using SistemaCitasMedicas.dominio;
using SistemaCitasMedicas.Repositorios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCitasMedicas.Repositorios.Memoria
{
    public class PacienteRepositorioMemoria : IPacienteRepositorio
    {
        private List<Paciente> _pacientes = new List<Paciente>();
        public void Guardar (Paciente paciente)
        {
            _pacientes.Add(paciente);
        }
        public Paciente BuscarPorId(string id)
        {
            return _pacientes.FirstOrDefault(p => p.Id == id);
        }
        public List<Paciente> Listar()
        {
            return _pacientes;
        }
    }
}
