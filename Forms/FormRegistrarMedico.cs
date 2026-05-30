using System;
using System.Windows.Forms;
using SistemaCitasMedicas.Repositorios.Memoria;
using SistemaCitasMedicas.Servicios;

namespace SistemaCitasMedicas
{
    public partial class FormRegistrarMedico : Form
    {
        private MedicoServicio _servicio;

        // Constructor recibe los repositorios compartidos
        public FormRegistrarMedico(MedicoRepositorioMemoria medicoRepo, EspecialidadRepositorioMemoria especialidadRepo)
        {
            InitializeComponent();
            _servicio = new MedicoServicio(medicoRepo);

            // Cargar las especialidades en el combo
            foreach (var especialidad in especialidadRepo.Listar())
            {
                EspecialidadRegisMedcomboBox.Items.Add(especialidad.Nombre);
            }
        }

        private void FormRegistrarMedico_Load(object sender, EventArgs e)
        {
        }

        private void GuardarRegisMedBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = NomMedicoRegistextBox.Text;
                string especialidad = EspecialidadRegisMedcomboBox.Text;

                _servicio.RegistrarMedico(nombre, especialidad);

                MessageBox.Show("Médico registrado correctamente.");

                NomMedicoRegistextBox.Text = "";
                EspecialidadRegisMedcomboBox.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}