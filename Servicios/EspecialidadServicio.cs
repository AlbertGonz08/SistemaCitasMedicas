using System;
using System.Collections.Generic;
using SistemaCitasMedicas.dominio;
using SistemaCitasMedicas.Repositorios.Interfaces;

namespace SistemaCitasMedicas.Servicios
{
    public class EspecialidadServicio
    {
        
        private IEspecialidadRepositorio _repositorio;

        
        public EspecialidadServicio(IEspecialidadRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        // Registra una especialidad nueva
        public void RegistrarEspecialidad(string nombre)
        {
            
            if (nombre == "")
            {
                throw new Exception("El nombre de la especialidad es obligatorio.");
            }

            
            Especialidad nuevaEspecialidad = new Especialidad(nombre);

            
            _repositorio.Guardar(nuevaEspecialidad);
        }

        // Devuelve la lista de todas las especialidades
        public List<Especialidad> ObtenerTodas()
        {
            return _repositorio.Listar();
        }
    }
}