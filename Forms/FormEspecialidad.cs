using System;
using System.Windows.Forms;
using SistemaCitasMedicas.Repositorios.Memoria;
using SistemaCitasMedicas.Servicios;

namespace SistemaCitasMedicas.Forms
{
    public partial class FormEspecialidad : Form
    {
        private EspecialidadServicio _servicio;

        // repositorio compartido
        public FormEspecialidad(EspecialidadRepositorioMemoria repositorio)
        {
            InitializeComponent();
            _servicio = new EspecialidadServicio(repositorio);
        }

        private void GuardarNomNuevaEspLbl_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = NomNuevaEsptextBox.Text;

                _servicio.RegistrarEspecialidad(nombre);

                MessageBox.Show("Especialidad registrada correctamente.");

                NomNuevaEsptextBox.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}