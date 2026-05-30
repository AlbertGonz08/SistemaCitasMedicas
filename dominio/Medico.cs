using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCitasMedicas.dominio
{
    public class Medico
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string EspecialidadId { get; set; }

        public Medico (string nombre, string especialidadId)
        {
            Id = Guid.NewGuid().ToString ();
            Nombre = nombre;
            EspecialidadId = especialidadId;
        }
    }
}
