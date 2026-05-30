namespace SistemaCitasMedicas
{
    partial class FormGestionDeCitas : Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            NomPacienteLbl = new Label();
            NomPacientetextBox = new TextBox();
            MedicoLbl = new Label();
            MedicoscomboBox = new ComboBox();
            EspecialidadLbl = new Label();
            EspecialidadcomboBox = new ComboBox();
            FechaLbl = new Label();
            dateTimePickerPARAFECHA = new DateTimePicker();
            dateTimePickerPARAHORA = new DateTimePicker();
            HoraLbl = new Label();
            EstadoLbl = new Label();
            EstadocomboBox = new ComboBox();
            MotivoLbl = new Label();
            MotivotextBox = new TextBox();
            Agendarbutton = new Button();
            Reprogramarbutton = new Button();
            Cancelarbutton = new Button();
            Limpiarbutton = new Button();
            NuevaCitalbl = new Label();
            dataGridView1 = new DataGridView();
            PacienteColum = new DataGridViewTextBoxColumn();
            MedicoColum = new DataGridViewTextBoxColumn();
            EspecialidadColum = new DataGridViewTextBoxColumn();
            FechaColum = new DataGridViewTextBoxColumn();
            HoraColum = new DataGridViewTextBoxColumn();
            EstadoColum = new DataGridViewTextBoxColumn();
            MotivoColum = new DataGridViewTextBoxColumn();
            IdColum = new DataGridViewTextBoxColumn();
            BuscarTextBox = new TextBox();
            BuscarButton = new Button();
            RecordatorioButton = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cooper Black", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(119, 46);
            label1.Name = "label1";
            label1.Size = new Size(294, 39);
            label1.TabIndex = 0;
            label1.Text = "Gestión de Citas";
            label1.Click += label1_Click;
            // 
            // NomPacienteLbl
            // 
            NomPacienteLbl.AutoSize = true;
            NomPacienteLbl.Location = new Point(141, 137);
            NomPacienteLbl.Name = "NomPacienteLbl";
            NomPacienteLbl.Size = new Size(67, 20);
            NomPacienteLbl.TabIndex = 1;
            NomPacienteLbl.Text = "Paciente:";
            // 
            // NomPacientetextBox
            // 
            NomPacientetextBox.Location = new Point(243, 130);
            NomPacientetextBox.Name = "NomPacientetextBox";
            NomPacientetextBox.Size = new Size(151, 27);
            NomPacientetextBox.TabIndex = 2;
            // 
            // MedicoLbl
            // 
            MedicoLbl.AutoSize = true;
            MedicoLbl.Location = new Point(141, 178);
            MedicoLbl.Name = "MedicoLbl";
            MedicoLbl.Size = new Size(62, 20);
            MedicoLbl.TabIndex = 3;
            MedicoLbl.Text = "Médico:";
            // 
            // MedicoscomboBox
            // 
            MedicoscomboBox.FormattingEnabled = true;
            MedicoscomboBox.Location = new Point(243, 175);
            MedicoscomboBox.Name = "MedicoscomboBox";
            MedicoscomboBox.Size = new Size(151, 28);
            MedicoscomboBox.TabIndex = 4;
            // 
            // EspecialidadLbl
            // 
            EspecialidadLbl.AutoSize = true;
            EspecialidadLbl.Location = new Point(141, 220);
            EspecialidadLbl.Name = "EspecialidadLbl";
            EspecialidadLbl.Size = new Size(96, 20);
            EspecialidadLbl.TabIndex = 5;
            EspecialidadLbl.Text = "Especialidad:";
            // 
            // EspecialidadcomboBox
            // 
            EspecialidadcomboBox.FormattingEnabled = true;
            EspecialidadcomboBox.Location = new Point(243, 217);
            EspecialidadcomboBox.Name = "EspecialidadcomboBox";
            EspecialidadcomboBox.Size = new Size(151, 28);
            EspecialidadcomboBox.TabIndex = 6;
            // 
            // FechaLbl
            // 
            FechaLbl.AutoSize = true;
            FechaLbl.Location = new Point(444, 130);
            FechaLbl.Name = "FechaLbl";
            FechaLbl.Size = new Size(50, 20);
            FechaLbl.TabIndex = 7;
            FechaLbl.Text = "Fecha:";
            // 
            // dateTimePickerPARAFECHA
            // 
            dateTimePickerPARAFECHA.Location = new Point(507, 128);
            dateTimePickerPARAFECHA.Name = "dateTimePickerPARAFECHA";
            dateTimePickerPARAFECHA.Size = new Size(272, 27);
            dateTimePickerPARAFECHA.TabIndex = 8;
            // 
            // dateTimePickerPARAHORA
            // 
            dateTimePickerPARAHORA.Format = DateTimePickerFormat.Time;
            dateTimePickerPARAHORA.Location = new Point(507, 173);
            dateTimePickerPARAHORA.Name = "dateTimePickerPARAHORA";
            dateTimePickerPARAHORA.ShowUpDown = true;
            dateTimePickerPARAHORA.Size = new Size(272, 27);
            dateTimePickerPARAHORA.TabIndex = 9;
            // 
            // HoraLbl
            // 
            HoraLbl.AutoSize = true;
            HoraLbl.Location = new Point(444, 175);
            HoraLbl.Name = "HoraLbl";
            HoraLbl.Size = new Size(45, 20);
            HoraLbl.TabIndex = 10;
            HoraLbl.Text = "Hora:";
            // 
            // EstadoLbl
            // 
            EstadoLbl.AutoSize = true;
            EstadoLbl.Location = new Point(444, 220);
            EstadoLbl.Name = "EstadoLbl";
            EstadoLbl.Size = new Size(57, 20);
            EstadoLbl.TabIndex = 11;
            EstadoLbl.Text = "Estado:";
            // 
            // EstadocomboBox
            // 
            EstadocomboBox.FormattingEnabled = true;
            EstadocomboBox.Location = new Point(507, 217);
            EstadocomboBox.Name = "EstadocomboBox";
            EstadocomboBox.Size = new Size(151, 28);
            EstadocomboBox.TabIndex = 12;
            // 
            // MotivoLbl
            // 
            MotivoLbl.AutoSize = true;
            MotivoLbl.Location = new Point(444, 258);
            MotivoLbl.Name = "MotivoLbl";
            MotivoLbl.Size = new Size(59, 20);
            MotivoLbl.TabIndex = 13;
            MotivoLbl.Text = "Motivo:";
            // 
            // MotivotextBox
            // 
            MotivotextBox.Location = new Point(507, 255);
            MotivotextBox.Name = "MotivotextBox";
            MotivotextBox.Size = new Size(151, 27);
            MotivotextBox.TabIndex = 14;
            // 
            // Agendarbutton
            // 
            Agendarbutton.Location = new Point(250, 329);
            Agendarbutton.Name = "Agendarbutton";
            Agendarbutton.Size = new Size(94, 29);
            Agendarbutton.TabIndex = 15;
            Agendarbutton.Text = "Agendar";
            Agendarbutton.UseVisualStyleBackColor = true;
            Agendarbutton.Click += Agendarbutton_Click;
            // 
            // Reprogramarbutton
            // 
            Reprogramarbutton.Location = new Point(362, 329);
            Reprogramarbutton.Name = "Reprogramarbutton";
            Reprogramarbutton.Size = new Size(111, 29);
            Reprogramarbutton.TabIndex = 16;
            Reprogramarbutton.Text = "Reprogramar";
            Reprogramarbutton.UseVisualStyleBackColor = true;
            Reprogramarbutton.Click += Reprogramarbutton_Click;
            // 
            // Cancelarbutton
            // 
            Cancelarbutton.Location = new Point(490, 329);
            Cancelarbutton.Name = "Cancelarbutton";
            Cancelarbutton.Size = new Size(94, 29);
            Cancelarbutton.TabIndex = 17;
            Cancelarbutton.Text = "Cancelar";
            Cancelarbutton.UseVisualStyleBackColor = true;
            Cancelarbutton.Click += Cancelarbutton_Click;
            // 
            // Limpiarbutton
            // 
            Limpiarbutton.Location = new Point(600, 329);
            Limpiarbutton.Name = "Limpiarbutton";
            Limpiarbutton.Size = new Size(94, 29);
            Limpiarbutton.TabIndex = 18;
            Limpiarbutton.Text = "Limpiar";
            Limpiarbutton.UseVisualStyleBackColor = true;
            Limpiarbutton.Click += Limpiarbutton_Click;
            // 
            // NuevaCitalbl
            // 
            NuevaCitalbl.AutoSize = true;
            NuevaCitalbl.Font = new Font("Cooper Black", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NuevaCitalbl.Location = new Point(141, 96);
            NuevaCitalbl.Name = "NuevaCitalbl";
            NuevaCitalbl.Size = new Size(92, 17);
            NuevaCitalbl.TabIndex = 19;
            NuevaCitalbl.Text = "Nueva Cita";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { PacienteColum, MedicoColum, EspecialidadColum, FechaColum, HoraColum, EstadoColum, MotivoColum });
            dataGridView1.Location = new Point(119, 376);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(928, 188);
            dataGridView1.TabIndex = 20;
            // 
            // PacienteColum
            // 
            PacienteColum.HeaderText = "Paciente";
            PacienteColum.MinimumWidth = 6;
            PacienteColum.Name = "PacienteColum";
            PacienteColum.Width = 125;
            // 
            // MedicoColum
            // 
            MedicoColum.HeaderText = "Médico";
            MedicoColum.MinimumWidth = 6;
            MedicoColum.Name = "MedicoColum";
            MedicoColum.Width = 125;
            // 
            // EspecialidadColum
            // 
            EspecialidadColum.HeaderText = "Especialidad";
            EspecialidadColum.MinimumWidth = 6;
            EspecialidadColum.Name = "EspecialidadColum";
            EspecialidadColum.Width = 125;
            // 
            // FechaColum
            // 
            FechaColum.HeaderText = "Fecha";
            FechaColum.MinimumWidth = 6;
            FechaColum.Name = "FechaColum";
            FechaColum.Width = 125;
            // 
            // HoraColum
            // 
            HoraColum.HeaderText = "Hora";
            HoraColum.MinimumWidth = 6;
            HoraColum.Name = "HoraColum";
            HoraColum.Width = 125;
            // 
            // EstadoColum
            // 
            EstadoColum.HeaderText = "Estado";
            EstadoColum.MinimumWidth = 6;
            EstadoColum.Name = "EstadoColum";
            EstadoColum.Width = 125;
            // 
            // MotivoColum
            // 
            MotivoColum.HeaderText = "Motivo";
            MotivoColum.MinimumWidth = 6;
            MotivoColum.Name = "MotivoColum";
            MotivoColum.Width = 125;
            // 
            // IdColum
            // 
            IdColum.HeaderText = "Id";
            IdColum.MinimumWidth = 6;
            IdColum.Name = "IdColum";
            IdColum.Visible = false;
            IdColum.Width = 125;
            // 
            // BuscarTextBox
            // 
            BuscarTextBox.Location = new Point(119, 289);
            BuscarTextBox.Name = "BuscarTextBox";
            BuscarTextBox.Size = new Size(204, 27);
            BuscarTextBox.TabIndex = 21;
            // 
            // BuscarButton
            // 
            BuscarButton.Location = new Point(364, 290);
            BuscarButton.Name = "BuscarButton";
            BuscarButton.Size = new Size(94, 29);
            BuscarButton.TabIndex = 22;
            BuscarButton.Text = "Buscar";
            BuscarButton.UseVisualStyleBackColor = true;
            BuscarButton.Click += BuscarButton_Click;
            // 
            // RecordatorioButton
            // 
            RecordatorioButton.Location = new Point(700, 329);
            RecordatorioButton.Name = "RecordatorioButton";
            RecordatorioButton.Size = new Size(106, 29);
            RecordatorioButton.TabIndex = 23;
            RecordatorioButton.Text = "Recordatorio";
            RecordatorioButton.UseVisualStyleBackColor = true;
            RecordatorioButton.Click += RecordatorioButton_Click;
            // 
            // FormGestionDeCitas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1053, 654);
            Controls.Add(RecordatorioButton);
            Controls.Add(BuscarButton);
            Controls.Add(BuscarTextBox);
            Controls.Add(dataGridView1);
            Controls.Add(NuevaCitalbl);
            Controls.Add(Limpiarbutton);
            Controls.Add(Cancelarbutton);
            Controls.Add(Reprogramarbutton);
            Controls.Add(Agendarbutton);
            Controls.Add(MotivotextBox);
            Controls.Add(MotivoLbl);
            Controls.Add(EstadocomboBox);
            Controls.Add(EstadoLbl);
            Controls.Add(HoraLbl);
            Controls.Add(dateTimePickerPARAHORA);
            Controls.Add(dateTimePickerPARAFECHA);
            Controls.Add(FechaLbl);
            Controls.Add(EspecialidadcomboBox);
            Controls.Add(EspecialidadLbl);
            Controls.Add(MedicoscomboBox);
            Controls.Add(MedicoLbl);
            Controls.Add(NomPacientetextBox);
            Controls.Add(NomPacienteLbl);
            Controls.Add(label1);
            Name = "FormGestionDeCitas";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label NomPacienteLbl;
        private TextBox NomPacientetextBox;
        private Label MedicoLbl;
        private ComboBox MedicoscomboBox;
        private Label EspecialidadLbl;
        private ComboBox EspecialidadcomboBox;
        private Label FechaLbl;
        private DateTimePicker dateTimePickerPARAFECHA;
        private DateTimePicker dateTimePickerPARAHORA;
        private Label HoraLbl;
        private Label EstadoLbl;
        private ComboBox EstadocomboBox;
        private Label MotivoLbl;
        private TextBox MotivotextBox;
        private Button Agendarbutton;
        private Button Reprogramarbutton;
        private Button Cancelarbutton;
        private Button Limpiarbutton;
        private Label NuevaCitalbl;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn IdColum;
        private DataGridViewTextBoxColumn PacienteColum;
        private DataGridViewTextBoxColumn MedicoColum;
        private DataGridViewTextBoxColumn EspecialidadColum;
        private DataGridViewTextBoxColumn FechaColum;
        private DataGridViewTextBoxColumn HoraColum;
        private DataGridViewTextBoxColumn EstadoColum;
        private DataGridViewTextBoxColumn MotivoColum;
        private TextBox BuscarTextBox;
        private Button BuscarButton;
        private Button RecordatorioButton;
    }
}
