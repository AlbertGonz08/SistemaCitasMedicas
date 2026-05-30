namespace SistemaCitasMedicas
{
    partial class FormRegistrarPacientes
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
            label1 = new Label();
            NomPacienteRegisLbl = new Label();
            NomPacienteRegistextBox = new TextBox();
            CedulaPacienteRegisLbl = new Label();
            CedulaPacienteRegistextBox = new TextBox();
            CorreoPacienteRegisLbl = new Label();
            CorreoPacienteRegistextBox = new TextBox();
            TelPacienteRegisLbl = new Label();
            TelPacienteRegistextBox = new TextBox();
            GuardarPacienteRegisBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cooper Black", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(119, 48);
            label1.Name = "label1";
            label1.Size = new Size(352, 39);
            label1.TabIndex = 0;
            label1.Text = "Registrar Pacientes";
            // 
            // NomPacienteRegisLbl
            // 
            NomPacienteRegisLbl.AutoSize = true;
            NomPacienteRegisLbl.Location = new Point(119, 102);
            NomPacienteRegisLbl.Name = "NomPacienteRegisLbl";
            NomPacienteRegisLbl.Size = new Size(67, 20);
            NomPacienteRegisLbl.TabIndex = 1;
            NomPacienteRegisLbl.Text = "Nombre:";
            // 
            // NomPacienteRegistextBox
            // 
            NomPacienteRegistextBox.Location = new Point(192, 99);
            NomPacienteRegistextBox.Name = "NomPacienteRegistextBox";
            NomPacienteRegistextBox.Size = new Size(155, 27);
            NomPacienteRegistextBox.TabIndex = 2;
            // 
            // CedulaPacienteRegisLbl
            // 
            CedulaPacienteRegisLbl.AutoSize = true;
            CedulaPacienteRegisLbl.Location = new Point(119, 137);
            CedulaPacienteRegisLbl.Name = "CedulaPacienteRegisLbl";
            CedulaPacienteRegisLbl.Size = new Size(58, 20);
            CedulaPacienteRegisLbl.TabIndex = 3;
            CedulaPacienteRegisLbl.Text = "Cédula:";
            // 
            // CedulaPacienteRegistextBox
            // 
            CedulaPacienteRegistextBox.Location = new Point(192, 134);
            CedulaPacienteRegistextBox.Name = "CedulaPacienteRegistextBox";
            CedulaPacienteRegistextBox.Size = new Size(155, 27);
            CedulaPacienteRegistextBox.TabIndex = 4;
            // 
            // CorreoPacienteRegisLbl
            // 
            CorreoPacienteRegisLbl.AutoSize = true;
            CorreoPacienteRegisLbl.Location = new Point(119, 174);
            CorreoPacienteRegisLbl.Name = "CorreoPacienteRegisLbl";
            CorreoPacienteRegisLbl.Size = new Size(57, 20);
            CorreoPacienteRegisLbl.TabIndex = 5;
            CorreoPacienteRegisLbl.Text = "Correo:";
            // 
            // CorreoPacienteRegistextBox
            // 
            CorreoPacienteRegistextBox.Location = new Point(192, 171);
            CorreoPacienteRegistextBox.Name = "CorreoPacienteRegistextBox";
            CorreoPacienteRegistextBox.Size = new Size(155, 27);
            CorreoPacienteRegistextBox.TabIndex = 6;
            // 
            // TelPacienteRegisLbl
            // 
            TelPacienteRegisLbl.AutoSize = true;
            TelPacienteRegisLbl.Location = new Point(119, 208);
            TelPacienteRegisLbl.Name = "TelPacienteRegisLbl";
            TelPacienteRegisLbl.Size = new Size(70, 20);
            TelPacienteRegisLbl.TabIndex = 7;
            TelPacienteRegisLbl.Text = "Teléfono:";
            // 
            // TelPacienteRegistextBox
            // 
            TelPacienteRegistextBox.Location = new Point(192, 205);
            TelPacienteRegistextBox.Name = "TelPacienteRegistextBox";
            TelPacienteRegistextBox.Size = new Size(155, 27);
            TelPacienteRegistextBox.TabIndex = 8;
            // 
            // GuardarPacienteRegisBtn
            // 
            GuardarPacienteRegisBtn.Location = new Point(227, 249);
            GuardarPacienteRegisBtn.Name = "GuardarPacienteRegisBtn";
            GuardarPacienteRegisBtn.Size = new Size(94, 29);
            GuardarPacienteRegisBtn.TabIndex = 9;
            GuardarPacienteRegisBtn.Text = "Guardar";
            GuardarPacienteRegisBtn.UseVisualStyleBackColor = true;
            GuardarPacienteRegisBtn.Click += GuardarPacienteRegisBtn_Click;
            // 
            // FormRegistrarPacientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(GuardarPacienteRegisBtn);
            Controls.Add(TelPacienteRegistextBox);
            Controls.Add(TelPacienteRegisLbl);
            Controls.Add(CorreoPacienteRegistextBox);
            Controls.Add(CorreoPacienteRegisLbl);
            Controls.Add(CedulaPacienteRegistextBox);
            Controls.Add(CedulaPacienteRegisLbl);
            Controls.Add(NomPacienteRegistextBox);
            Controls.Add(NomPacienteRegisLbl);
            Controls.Add(label1);
            Name = "FormRegistrarPacientes";
            Text = "FormRegistrarPacientes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label NomPacienteRegisLbl;
        private TextBox NomPacienteRegistextBox;
        private Label CedulaPacienteRegisLbl;
        private TextBox CedulaPacienteRegistextBox;
        private Label CorreoPacienteRegisLbl;
        private TextBox CorreoPacienteRegistextBox;
        private Label TelPacienteRegisLbl;
        private TextBox TelPacienteRegistextBox;
        private Button GuardarPacienteRegisBtn;
    }
}