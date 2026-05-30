namespace SistemaCitasMedicas.Forms
{
    partial class FormEspecialidad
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
            NuevaEspecialidadLbl = new Label();
            NomNuevaEspLbl = new Label();
            NomNuevaEsptextBox = new TextBox();
            GuardarNomNuevaEspLbl = new Button();
            SuspendLayout();
            // 
            // NuevaEspecialidadLbl
            // 
            NuevaEspecialidadLbl.AutoSize = true;
            NuevaEspecialidadLbl.Font = new Font("Cooper Black", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NuevaEspecialidadLbl.ForeColor = SystemColors.Highlight;
            NuevaEspecialidadLbl.Location = new Point(123, 43);
            NuevaEspecialidadLbl.Name = "NuevaEspecialidadLbl";
            NuevaEspecialidadLbl.Size = new Size(405, 39);
            NuevaEspecialidadLbl.TabIndex = 0;
            NuevaEspecialidadLbl.Text = "Registrar Especialidad";
            // 
            // NomNuevaEspLbl
            // 
            NomNuevaEspLbl.AutoSize = true;
            NomNuevaEspLbl.Location = new Point(138, 117);
            NomNuevaEspLbl.Name = "NomNuevaEspLbl";
            NomNuevaEspLbl.Size = new Size(192, 20);
            NomNuevaEspLbl.TabIndex = 1;
            NomNuevaEspLbl.Text = "Nombre de la Especialidad:";
            // 
            // NomNuevaEsptextBox
            // 
            NomNuevaEsptextBox.Location = new Point(336, 114);
            NomNuevaEsptextBox.Name = "NomNuevaEsptextBox";
            NomNuevaEsptextBox.Size = new Size(170, 27);
            NomNuevaEsptextBox.TabIndex = 2;
            // 
            // GuardarNomNuevaEspLbl
            // 
            GuardarNomNuevaEspLbl.Location = new Point(261, 153);
            GuardarNomNuevaEspLbl.Name = "GuardarNomNuevaEspLbl";
            GuardarNomNuevaEspLbl.Size = new Size(94, 29);
            GuardarNomNuevaEspLbl.TabIndex = 3;
            GuardarNomNuevaEspLbl.Text = "Guardar";
            GuardarNomNuevaEspLbl.UseVisualStyleBackColor = true;
            GuardarNomNuevaEspLbl.Click += GuardarNomNuevaEspLbl_Click;
            // 
            // FormEspecialidad
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(GuardarNomNuevaEspLbl);
            Controls.Add(NomNuevaEsptextBox);
            Controls.Add(NomNuevaEspLbl);
            Controls.Add(NuevaEspecialidadLbl);
            Name = "FormEspecialidad";
            Text = "FormEspecialidad";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label NuevaEspecialidadLbl;
        private Label NomNuevaEspLbl;
        private TextBox NomNuevaEsptextBox;
        private Button GuardarNomNuevaEspLbl;
    }
}