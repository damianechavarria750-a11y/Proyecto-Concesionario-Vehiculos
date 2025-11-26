namespace proyectofinalconsecionario
{
    partial class FormDetallesVehiculo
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
            pbImagen = new PictureBox();
            lblMarca = new Label();
            lblModelo = new Label();
            lblAño = new Label();
            lblPrecio = new Label();
            btnVolver = new Button();
            ((System.ComponentModel.ISupportInitialize)pbImagen).BeginInit();
            SuspendLayout();
            // 
            // pbImagen
            // 
            pbImagen.Location = new Point(211, 12);
            pbImagen.Name = "pbImagen";
            pbImagen.Size = new Size(558, 397);
            pbImagen.SizeMode = PictureBoxSizeMode.StretchImage;
            pbImagen.TabIndex = 0;
            pbImagen.TabStop = false;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 20F);
            lblMarca.Location = new Point(211, 441);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(90, 37);
            lblMarca.TabIndex = 1;
            lblMarca.Text = "Marca";
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Font = new Font("Segoe UI", 20F);
            lblModelo.Location = new Point(211, 498);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(110, 37);
            lblModelo.TabIndex = 2;
            lblModelo.Text = "Modelo";
            // 
            // lblAño
            // 
            lblAño.AutoSize = true;
            lblAño.Font = new Font("Segoe UI", 20F);
            lblAño.Location = new Point(211, 553);
            lblAño.Name = "lblAño";
            lblAño.Size = new Size(65, 37);
            lblAño.TabIndex = 3;
            lblAño.Text = "Año";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 20F);
            lblPrecio.Location = new Point(211, 605);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(90, 37);
            lblPrecio.TabIndex = 4;
            lblPrecio.Text = "Precio";
            // 
            // btnVolver
            // 
            btnVolver.Font = new Font("Segoe UI", 12F);
            btnVolver.Location = new Point(12, 35);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(75, 34);
            btnVolver.TabIndex = 5;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // FormDetallesVehiculo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1019, 855);
            Controls.Add(btnVolver);
            Controls.Add(lblPrecio);
            Controls.Add(lblAño);
            Controls.Add(lblModelo);
            Controls.Add(lblMarca);
            Controls.Add(pbImagen);
            Name = "FormDetallesVehiculo";
            Text = "FormDetallesVehiculo";
            ((System.ComponentModel.ISupportInitialize)pbImagen).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbImagen;
        private Label lblMarca;
        private Label lblModelo;
        private Label lblAño;
        private Label lblPrecio;
        private Button btnVolver;
    }
}