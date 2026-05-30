namespace SistemaCitasMedicas.Forms
{
    partial class FormMainPanel
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelMenuCont = new Panel();
            GestionCitasMenuBtn = new Button();
            RegistrarPacienteMenubtn = new Button();
            RegistrarMedicosMenuBtn = new Button();
            panelContenedor = new Panel();
            label1 = new Label();
            RegisEspecialidadMenuBtn = new Button();
            panelMenuCont.SuspendLayout();
            panelContenedor.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenuCont
            // 
            panelMenuCont.BackColor = SystemColors.AppWorkspace;
            panelMenuCont.Controls.Add(RegisEspecialidadMenuBtn);
            panelMenuCont.Controls.Add(GestionCitasMenuBtn);
            panelMenuCont.Controls.Add(RegistrarPacienteMenubtn);
            panelMenuCont.Controls.Add(RegistrarMedicosMenuBtn);
            panelMenuCont.Dock = DockStyle.Left;
            panelMenuCont.Location = new Point(0, 0);
            panelMenuCont.Name = "panelMenuCont";
            panelMenuCont.Size = new Size(152, 782);
            panelMenuCont.TabIndex = 0;
            // 
            // GestionCitasMenuBtn
            // 
            GestionCitasMenuBtn.Location = new Point(21, 230);
            GestionCitasMenuBtn.Name = "GestionCitasMenuBtn";
            GestionCitasMenuBtn.Size = new Size(103, 60);
            GestionCitasMenuBtn.TabIndex = 5;
            GestionCitasMenuBtn.Text = "Gestión de citas";
            GestionCitasMenuBtn.UseVisualStyleBackColor = true;
            GestionCitasMenuBtn.Click += GestionCitasMenuBtn_Click;
            // 
            // RegistrarPacienteMenubtn
            // 
            RegistrarPacienteMenubtn.Location = new Point(21, 98);
            RegistrarPacienteMenubtn.Name = "RegistrarPacienteMenubtn";
            RegistrarPacienteMenubtn.Size = new Size(103, 60);
            RegistrarPacienteMenubtn.TabIndex = 3;
            RegistrarPacienteMenubtn.Text = "Registrar pacientes";
            RegistrarPacienteMenubtn.UseVisualStyleBackColor = true;
            RegistrarPacienteMenubtn.Click += RegistrarPacienteMenubtn_Click;
            // 
            // RegistrarMedicosMenuBtn
            // 
            RegistrarMedicosMenuBtn.Location = new Point(21, 164);
            RegistrarMedicosMenuBtn.Name = "RegistrarMedicosMenuBtn";
            RegistrarMedicosMenuBtn.Size = new Size(103, 60);
            RegistrarMedicosMenuBtn.TabIndex = 4;
            RegistrarMedicosMenuBtn.Text = "Registrar médicos";
            RegistrarMedicosMenuBtn.UseVisualStyleBackColor = true;
            RegistrarMedicosMenuBtn.Click += RegistrarMedicosMenuBtn_Click;
            // 
            // panelContenedor
            // 
            panelContenedor.Controls.Add(label1);
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(152, 0);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(1065, 782);
            panelContenedor.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cooper Black", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(42, 170);
            label1.Name = "label1";
            label1.Size = new Size(826, 39);
            label1.TabIndex = 0;
            label1.Text = "<-------------------  Bienvenido, seleccione una opción";
            label1.Click += label1_Click;
            // 
            // RegisEspecialidadMenuBtn
            // 
            RegisEspecialidadMenuBtn.Location = new Point(21, 296);
            RegisEspecialidadMenuBtn.Name = "RegisEspecialidadMenuBtn";
            RegisEspecialidadMenuBtn.Size = new Size(103, 60);
            RegisEspecialidadMenuBtn.TabIndex = 6;
            RegisEspecialidadMenuBtn.Text = "Registrar Especialidad";
            RegisEspecialidadMenuBtn.UseVisualStyleBackColor = true;
            RegisEspecialidadMenuBtn.Click += RegisEspecialidadMenuBtn_Click;
            // 
            // FormMainPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1217, 782);
            Controls.Add(panelContenedor);
            Controls.Add(panelMenuCont);
            Name = "FormMainPanel";
            Text = "FormMainPanel";
            panelMenuCont.ResumeLayout(false);
            panelContenedor.ResumeLayout(false);
            panelContenedor.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenuCont;
        private Panel panelContenedor;
        private Button GestionCitasMenuBtn;
        private Button RegistrarPacienteMenubtn;
        private Button RegistrarMedicosMenuBtn;
        private Label label1;
        private Button RegisEspecialidadMenuBtn;
    }
}