using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaCitasMedicas.dominio;
using SistemaCitasMedicas.Repositorios.Interfaces;



namespace SistemaCitasMedicas.Servicios
{
    public class PacienteServicio
    {
        //Para guardar en el repositorio
        private IPacienteRepositorio _repositorio;

        public PacienteServicio (IPacienteRepositorio repositorio)
        {
            _repositorio = repositorio;
        }
        //Para registrar un paciente nuevo
        public void RegistrarPaciente (string nombre, string cedula, string correo, string telefono)
        {
            if (nombre == "" || cedula == "")
            {
                throw new Exception("Su Nombre y cédula son obligatorios.");

            }
            Paciente nuevoPaciente = new Paciente(nombre, cedula, correo, telefono);
            _repositorio.Guardar(nuevoPaciente);
        }
        public List<Paciente> ObtenerTodos()
        {
            return _repositorio.Listar();
        }
    }
}
