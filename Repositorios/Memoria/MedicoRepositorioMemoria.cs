using SistemaCitasMedicas.dominio;
using SistemaCitasMedicas.Repositorios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCitasMedicas.Repositorios.Memoria
{
    public class MedicoRepositorioMemoria : IMedicoRepositorio
    {
        private List<Medico> _medicos = new List<Medico>();
        public void Guardar (Medico medico)
        {
            _medicos.Add(medico);
        }
        public Medico BuscarPorId(string id)
        {
            return _medicos.FirstOrDefault(m => m.Id == id);
        }
        public List<Medico> Listar()
        {
            return _medicos;
        }
    }
}
