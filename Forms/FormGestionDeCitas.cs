using SistemaCitasMedicas.dominio;
using SistemaCitasMedicas.Infraestructura;
using SistemaCitasMedicas.Repositorios.Memoria;
using SistemaCitasMedicas.Servicios;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaCitasMedicas
{
    public partial class FormGestionDeCitas : Form
    {
        // Crear los repositorios y servicios 


        private CitaServicio _citaServicio;
        private PacienteServicio _pacienteServicio;
        private MedicoServicio _medicoServicio;
        private List<string> _idsCitas = new List<string>();

        private NotificadorEmail _notificador = new NotificadorEmail();

        public FormGestionDeCitas(CitaRepositorioMemoria citaRepo, PacienteRepositorioMemoria pacienteRepo, MedicoRepositorioMemoria medicoRepo, EspecialidadRepositorioMemoria especialidadRepo)
        {
            InitializeComponent();

            // Para iniciar los repositorios
            
            _citaServicio = new CitaServicio(citaRepo);
            _pacienteServicio = new PacienteServicio(pacienteRepo);
            _medicoServicio = new MedicoServicio(medicoRepo);

            
            EstadocomboBox.Items.Add("Agendada");
            EstadocomboBox.Items.Add("Cancelada");
            EstadocomboBox.Items.Add("Reprogramada");

            // Cargar médicos en el combo
            foreach (var medico in _medicoServicio.ObtenerTodos())
            {
                MedicoscomboBox.Items.Add(medico.Nombre);
            }

            // Cargar especialidades en el combo
            foreach (var especialidad in especialidadRepo.Listar())
            {
                EspecialidadcomboBox.Items.Add(especialidad.Nombre);
            }
        }

        // Agendar
        private void Agendarbutton_Click(object sender, EventArgs e)
        {
            try
            {
                // Tomar los datos de los campos
                string paciente = NomPacientetextBox.Text;
                string medico = MedicoscomboBox.Text;
                string especialidad = EspecialidadcomboBox.Text;
                string motivo = MotivotextBox.Text;

                // Combinar fecha y hora en un solo DateTime
                DateTime fecha = dateTimePickerPARAFECHA.Value.Date;
                DateTime hora = dateTimePickerPARAHORA.Value;
                DateTime fechaHora = fecha.Add(hora.TimeOfDay);

                // Le pedimos al servicio que agende la cita
                _citaServicio.AgendarCita(paciente, medico, especialidad, fechaHora, motivo);

                
                MessageBox.Show("Cita agendada correctamente.");

                
                CargarCitasEnTabla();

                
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        //cancelar
        private void Cancelarbutton_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una cita de la tabla.");
                    return;
                }

                
                int indice = dataGridView1.SelectedRows[0].Index;
                string id = _idsCitas[indice];

                _citaServicio.CancelarCita(id);
                MessageBox.Show("Cita cancelada correctamente.");
                CargarCitasEnTabla();
                dataGridView1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        //Reprogramar
        private void Reprogramarbutton_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una cita de la tabla.");
                    return;
                }

                int indice = dataGridView1.SelectedRows[0].Index;
                string id = _idsCitas[indice];

                DateTime fecha = dateTimePickerPARAFECHA.Value.Date;
                DateTime hora = dateTimePickerPARAHORA.Value;
                DateTime nuevaFecha = fecha.Add(hora.TimeOfDay);

                _citaServicio.ReprogramarCita(id, nuevaFecha);
                MessageBox.Show("Cita reprogramada correctamente.");
                CargarCitasEnTabla();
                dataGridView1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Limpiar
        private void Limpiarbutton_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        
        private void CargarCitasEnTabla()
        {
            dataGridView1.Rows.Clear();
            _idsCitas.Clear(); 

            List<Cita> citas = _citaServicio.ObtenerTodas();

            foreach (Cita cita in citas)
            {
                
                _idsCitas.Add(cita.Id);

                
                dataGridView1.Rows.Add(
                    cita.PacienteId,
                    cita.MedicoId,
                    cita.EspecialidadId,
                    cita.FechaHora.ToShortDateString(),
                    cita.FechaHora.ToShortTimeString(),
                    cita.Estado.ToString(),
                    cita.Motivo
                );
            }
        }

        // Método para limpiar todos los campos
        private void LimpiarCampos()
        {
            NomPacientetextBox.Text = "";
            MedicoscomboBox.SelectedIndex = -1;
            EspecialidadcomboBox.SelectedIndex = -1;
            MotivotextBox.Text = "";
            EstadocomboBox.SelectedIndex = -1;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }
        // Buscar citas por paciente, médico o fecha
        private void BuscarButton_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            _idsCitas.Clear();

            
            string buscar = BuscarTextBox.Text.ToLower();

            if (buscar == "")
            {
                MessageBox.Show("Escriba algo para buscar.");
                return;
            }

            List<Cita> citas = _citaServicio.ObtenerTodas();

            foreach (Cita cita in citas)
            {
                // Buscar en paciente, médico, especialidad y fecha
                if (cita.PacienteId.ToLower().Contains(buscar) ||
                    cita.MedicoId.ToLower().Contains(buscar) ||
                    cita.EspecialidadId.ToLower().Contains(buscar) ||
                    cita.FechaHora.ToShortDateString().Contains(buscar))
                {
                    _idsCitas.Add(cita.Id);
                    dataGridView1.Rows.Add(
                        cita.PacienteId,
                        cita.MedicoId,
                        cita.EspecialidadId,
                        cita.FechaHora.ToShortDateString(),
                        cita.FechaHora.ToShortTimeString(),
                        cita.Estado.ToString(),
                        cita.Motivo
                    );
                }
            }

            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron citas.");
                CargarCitasEnTabla();
            }
        }

        // Mostrar todas las citas sin filtro
        private void MostrarTodosButton_Click(object sender, EventArgs e)
        {
            BuscarTextBox.Text = "";
            CargarCitasEnTabla();
        }
        //Recordatorio
        private void RecordatorioButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una cita de la tabla.");
                    return;
                }

                int indice = dataGridView1.SelectedRows[0].Index;
                string id = _idsCitas[indice];

                // Buscar cita por Id
                Cita cita = _citaServicio.ObtenerTodas()
                    .Find(c => c.Id == id);

                if (cita == null)
                {
                    MessageBox.Show("No se encontró la cita.");
                    return;
                }

                // Enviar el recordatorio
                _notificador.EnviarRecordatorio(cita);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}