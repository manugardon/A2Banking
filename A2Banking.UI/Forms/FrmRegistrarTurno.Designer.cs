namespace A2Banking.UI.Forms
{
    partial class FrmRegistrarTurno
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
            label2 = new Label();
            label3 = new Label();
            cmbClientes = new ComboBox();
            cmbSucursales = new ComboBox();
            cmbServicios = new ComboBox();
            btnRegistrar = new Button();
            bSalir = new Button();
            btnGestionar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 27);
            label1.Name = "label1";
            label1.Size = new Size(65, 25);
            label1.TabIndex = 0;
            label1.Text = "Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 131);
            label2.Name = "label2";
            label2.Size = new Size(77, 25);
            label2.TabIndex = 1;
            label2.Text = "Sucursal";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 226);
            label3.Name = "label3";
            label3.Size = new Size(73, 25);
            label3.TabIndex = 2;
            label3.Text = "Servicio";
            // 
            // cmbClientes
            // 
            cmbClientes.FormattingEnabled = true;
            cmbClientes.Location = new Point(121, 27);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.Size = new Size(182, 33);
            cmbClientes.TabIndex = 3;
            // 
            // cmbSucursales
            // 
            cmbSucursales.FormattingEnabled = true;
            cmbSucursales.Location = new Point(121, 131);
            cmbSucursales.Name = "cmbSucursales";
            cmbSucursales.Size = new Size(182, 33);
            cmbSucursales.TabIndex = 4;
            // 
            // cmbServicios
            // 
            cmbServicios.FormattingEnabled = true;
            cmbServicios.Location = new Point(121, 226);
            cmbServicios.Name = "cmbServicios";
            cmbServicios.Size = new Size(182, 33);
            cmbServicios.TabIndex = 5;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(36, 342);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(238, 34);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "Registrar Turno";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // bSalir
            // 
            bSalir.Location = new Point(666, 342);
            bSalir.Name = "bSalir";
            bSalir.Size = new Size(112, 34);
            bSalir.TabIndex = 7;
            bSalir.Text = "Salir";
            bSalir.UseVisualStyleBackColor = true;
            bSalir.Click += bSalir_Click;
            // 
            // btnGestionar
            // 
            btnGestionar.Location = new Point(401, 342);
            btnGestionar.Name = "btnGestionar";
            btnGestionar.Size = new Size(112, 34);
            btnGestionar.TabIndex = 8;
            btnGestionar.Text = "Gestionar";
            btnGestionar.UseVisualStyleBackColor = true;
            btnGestionar.Click += btnGestionar_Click;
            // 
            // FrmRegistrarTurno
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGestionar);
            Controls.Add(bSalir);
            Controls.Add(btnRegistrar);
            Controls.Add(cmbServicios);
            Controls.Add(cmbSucursales);
            Controls.Add(cmbClientes);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmRegistrarTurno";
            Text = "FrmRegistrarTurno";
            Load += FrmRegistrarTurno_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cmbClientes;
        private ComboBox cmbSucursales;
        private ComboBox cmbServicios;
        private Button btnRegistrar;
        private Button bSalir;
        private Button btnGestionar;
    }
}