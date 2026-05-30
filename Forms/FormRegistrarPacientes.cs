using SistemaCitasMedicas.Repositorios.Memoria;
using SistemaCitasMedicas.Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaCitasMedicas
{
    public partial class FormRegistrarPacientes : Form
    {
        private PacienteRepositorioMemoria _repositorio = new PacienteRepositorioMemoria();
        private PacienteServicio _servicio;
        public FormRegistrarPacientes(PacienteRepositorioMemoria repositorio)
        {
            InitializeComponent();
            _servicio = new PacienteServicio(_repositorio);
        }

        // Cuando se hace clic en Guardar
        private void GuardarPacienteRegisBtn_Click(object sender, EventArgs e)
        {
            try
            {
                
                string nombre = NomPacienteRegistextBox.Text;
                string cedula = CedulaPacienteRegistextBox.Text;
                string correo = CorreoPacienteRegistextBox.Text;
                string telefono = TelPacienteRegistextBox.Text;

                
                _servicio.RegistrarPaciente(nombre, cedula, correo, telefono);

                
                MessageBox.Show("Paciente registrado correctamente.");

                
                NomPacienteRegistextBox.Text = "";
                CedulaPacienteRegistextBox.Text = "";
                CorreoPacienteRegistextBox.Text = "";
                TelPacienteRegistextBox.Text = "";
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}