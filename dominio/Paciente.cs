using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCitasMedicas.dominio
{
    public class Paciente
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }

        public Paciente (string nombre, string cedula, string correo, string telefono)
        {
            Id = Guid.NewGuid().ToString ();
            Nombre = nombre;
            Cedula = cedula;
            Correo = correo;
            Telefono = telefono;
        }
    }
}
