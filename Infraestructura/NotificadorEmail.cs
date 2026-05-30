using SistemaCitasMedicas.dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCitasMedicas.Infraestructura
{
    public class NotificadorEmail : INotificador
    {
        public void EnviarRecordatorio(Cita cita)
        {
            MessageBox.Show(
                "Recordatorio enviado por correo.\n" +
                "Cita agendada para: " + cita.FechaHora.ToString("dd/MM/yyy HH:mm") + "\n" +
                "Estado: " + cita.Estado.ToString(),
                "Recordatorio de Cita"
                );
        }
    }
}
