using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCitasMedicas.dominio
{
    public class Especialidad
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
         public Especialidad (string nombre)
        { 
            Id = Guid.NewGuid().ToString();
            Nombre = nombre;
        }
    }
}
