using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCitasMedicas.dominio
{
    public class Cita
    {
        public string Id { get; set; }
        public string PacienteId { get; set; }
        public string MedicoId { get; set; }
        public string EspecialidadId { get; set; }
        public DateTime FechaHora { get; set; }
        public EstadoCita Estado { get; set; }
        public string Motivo { get; set; }

        public Cita(string pacienteId, string medicoId, string especialidadId, DateTime fechaHora, string motivo)
        {
            Id = Guid.NewGuid().ToString();
            PacienteId = pacienteId;
            MedicoId = medicoId;
            EspecialidadId = especialidadId;
            FechaHora = fechaHora;
            Estado = EstadoCita.Agendada;
            Motivo = motivo;
        }
    }
}
