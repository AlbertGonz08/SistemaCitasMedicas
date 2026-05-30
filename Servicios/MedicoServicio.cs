using System;
using System.Collections.Generic;
using SistemaCitasMedicas.dominio;
using SistemaCitasMedicas.Repositorios.Interfaces;

namespace SistemaCitasMedicas.Servicios
{
    public class MedicoServicio
    {
        
        private IMedicoRepositorio _repositorio;

        
        public MedicoServicio(IMedicoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        // Registra un médico nuevo
        public void RegistrarMedico(string nombre, string especialidad)
        {
            
            if (nombre == "")
            {
                throw new Exception("El nombre del médico es obligatorio.");
            }

            
            Medico nuevoMedico = new Medico(nombre, especialidad);

            
            _repositorio.Guardar(nuevoMedico);
        }

        // Devuelve la lista de todos los médicos
        public List<Medico> ObtenerTodos()
        {
            return _repositorio.Listar();
        }
    }
}