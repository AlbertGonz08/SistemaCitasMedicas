using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCitasMedicas.Infraestructura
{
    public class Validador
    {
        public static bool CampoVacio(String campo)
        {
            return string.IsNullOrEmpty(campo);
        }
        // Verifica que una fecha no sea anterior a hoy
        public static bool FechaValida(DateTime fecha)
        {
            return fecha >= DateTime.Now;
        }
        // Verifica que una fecha y hora no estén en el pasado
        public static bool FechaHoraValida(DateTime fechaHora)
        {
            return fechaHora > DateTime.Now;
        }
    }
}
