namespace SistemaCitasMedicas
{
    partial class FormRegistrarMedico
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
            RegisMedicoTituLbl = new Label();
            NomRegisMedicoLbl = new Label();
            NomMedicoRegistextBox = new TextBox();
            EspecialidadRegisMedLbl = new Label();
            GuardarRegisMedBtn = new Button();
            EspecialidadRegisMedcomboBox = new ComboBox();
            SuspendLayout();
            // 
            // RegisMedicoTituLbl
            // 
            RegisMedicoTituLbl.AutoSize = true;
            RegisMedicoTituLbl.Font = new Font("Cooper Black", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RegisMedicoTituLbl.ForeColor = SystemColors.Highlight;
            RegisMedicoTituLbl.Location = new Point(120, 49);
            RegisMedicoTituLbl.Name = "RegisMedicoTituLbl";
            RegisMedicoTituLbl.Size = new Size(309, 39);
            RegisMedicoTituLbl.TabIndex = 0;
            RegisMedicoTituLbl.Text = "Registrar Médico";
            // 
            // NomRegisMedicoLbl
            // 
            NomRegisMedicoLbl.AutoSize = true;
            NomRegisMedicoLbl.Location = new Point(120, 121);
            NomRegisMedicoLbl.Name = "NomRegisMedicoLbl";
            NomRegisMedicoLbl.Size = new Size(118, 20);
            NomRegisMedicoLbl.TabIndex = 1;
            NomRegisMedicoLbl.Text = "Nombre Médico";
            // 
            // NomMedicoRegistextBox
            // 
            NomMedicoRegistextBox.Location = new Point(244, 118);
            NomMedicoRegistextBox.Name = "NomMedicoRegistextBox";
            NomMedicoRegistextBox.Size = new Size(151, 27);
            NomMedicoRegistextBox.TabIndex = 2;
            // 
            // EspecialidadRegisMedLbl
            // 
            EspecialidadRegisMedLbl.AutoSize = true;
            EspecialidadRegisMedLbl.Location = new Point(120, 168);
            EspecialidadRegisMedLbl.Name = "EspecialidadRegisMedLbl";
            EspecialidadRegisMedLbl.Size = new Size(93, 20);
            EspecialidadRegisMedLbl.TabIndex = 3;
            EspecialidadRegisMedLbl.Text = "Especialidad";
            // 
            // GuardarRegisMedBtn
            // 
            GuardarRegisMedBtn.Location = new Point(195, 213);
            GuardarRegisMedBtn.Name = "GuardarRegisMedBtn";
            GuardarRegisMedBtn.Size = new Size(94, 29);
            GuardarRegisMedBtn.TabIndex = 5;
            GuardarRegisMedBtn.Text = "Guardar";
            GuardarRegisMedBtn.UseVisualStyleBackColor = true;
            GuardarRegisMedBtn.Click += GuardarRegisMedBtn_Click;
            // 
            // EspecialidadRegisMedcomboBox
            // 
            EspecialidadRegisMedcomboBox.FormattingEnabled = true;
            EspecialidadRegisMedcomboBox.Location = new Point(244, 165);
            EspecialidadRegisMedcomboBox.Name = "EspecialidadRegisMedcomboBox";
            EspecialidadRegisMedcomboBox.Size = new Size(151, 28);
            EspecialidadRegisMedcomboBox.TabIndex = 6;
            // 
            // FormRegistrarMedico
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(EspecialidadRegisMedcomboBox);
            Controls.Add(GuardarRegisMedBtn);
            Controls.Add(EspecialidadRegisMedLbl);
            Controls.Add(NomMedicoRegistextBox);
            Controls.Add(NomRegisMedicoLbl);
            Controls.Add(RegisMedicoTituLbl);
            Name = "FormRegistrarMedico";
            Text = "Form1";
            Load += FormRegistrarMedico_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label RegisMedicoTituLbl;
        private Label NomRegisMedicoLbl;
        private TextBox NomMedicoRegistextBox;
        private Label EspecialidadRegisMedLbl;
        private Button GuardarRegisMedBtn;
        private ComboBox EspecialidadRegisMedcomboBox;
    }
}