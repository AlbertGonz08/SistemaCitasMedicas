using System.Windows.Forms;
using SistemaCitasMedicas.Repositorios.Memoria;
using SistemaCitasMedicas.Servicios;

namespace SistemaCitasMedicas.Forms
{
    public partial class FormMainPanel : Form
    {
        // Repositorios creados 
        private PacienteRepositorioMemoria _pacienteRepo = new PacienteRepositorioMemoria();
        private MedicoRepositorioMemoria _medicoRepo = new MedicoRepositorioMemoria();
        private CitaRepositorioMemoria _citaRepo = new CitaRepositorioMemoria();
        private EspecialidadRepositorioMemoria _especialidadRepo = new EspecialidadRepositorioMemoria();

        public FormMainPanel()
        {
            InitializeComponent();
        }

        private void RegistrarPacienteMenubtn_Click(object sender, EventArgs e)
        {
            panelContenedor.Controls.Clear();
            // pasar repositorio compartido
            FormRegistrarPacientes form = new FormRegistrarPacientes(_pacienteRepo);
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContenedor.Controls.Add(form);
            form.Show();
        }

        private void RegistrarMedicosMenuBtn_Click(object sender, EventArgs e)
        {
            panelContenedor.Controls.Clear();
            // pasar repositorio compartido
            FormRegistrarMedico form = new FormRegistrarMedico(_medicoRepo, _especialidadRepo);
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContenedor.Controls.Add(form);
            form.Show();
        }

        private void GestionCitasMenuBtn_Click(object sender, EventArgs e)
        {
            panelContenedor.Controls.Clear();
            // pasar todos los repositorios compartido
            FormGestionDeCitas form = new FormGestionDeCitas(_citaRepo, _pacienteRepo, _medicoRepo, _especialidadRepo);
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContenedor.Controls.Add(form);
            form.Show();
        }

        private void RegisEspecialidadMenuBtn_Click(object sender, EventArgs e)
        {
            panelContenedor.Controls.Clear();
            // Le pasamos el repositorio compartido
            FormEspecialidad form = new FormEspecialidad(_especialidadRepo);
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContenedor.Controls.Add(form);
            form.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}