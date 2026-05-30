using SistemaCitasMedicas.dominio;
using SistemaCitasMedicas.Repositorios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCitasMedicas.Servicios
{
    public class CitaServicio
    {
        private ICitaRepositorio _repositorio;

        public CitaServicio(ICitaRepositorio repositorio)
        {
            _repositorio = repositorio;

        }
        public void AgendarCita(string pacienteId, string medicoId, string especialidadId, DateTime fechaHora, string motivo)
        {
            if (pacienteId == "" || medicoId == "")
            {
                throw new Exception("Paciente y Medico son obligatorios.");
            }
            Cita nuevaCita = new Cita (pacienteId, medicoId, especialidadId, fechaHora, motivo);
            _repositorio.Guardar(nuevaCita);
        }
        // Cancela una cita buscándola por su Id
        public void CancelarCita(string id)
        {
            
            Cita cita = _repositorio.BuscarPorId(id);

            
            if (cita == null)
            {
                throw new Exception("No se encontró la cita.");
            }

            
            cita.Estado = EstadoCita.Cancelada;
        }

        // Reprograma una cita a una nueva fecha
        public void ReprogramarCita(string id, DateTime nuevaFecha)
        {
            
            Cita cita = _repositorio.BuscarPorId(id);

            
            if (cita == null)
            {
                throw new Exception("No se encontró la cita.");
            }

            
            cita.FechaHora = nuevaFecha;
            cita.Estado = EstadoCita.Reprogramada;
        }

        
        public List<Cita> ObtenerTodas()
        {
            return _repositorio.ListarTodas();
        }

        // Devuelve las citas de un paciente específico
        public List<Cita> ObtenerPorPaciente(string pacienteId)
        {
            return _repositorio.ListarPorPaciente(pacienteId);
        }

        public List<Cita> ObtenerPorMedico(string medicoId)
        {
            return _repositorio.ListarPorMedico(medicoId);
        }
    }
}
    

