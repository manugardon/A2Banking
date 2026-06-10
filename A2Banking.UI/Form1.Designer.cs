namespace A2Banking.UI
{
    partial class Form1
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
            Siguiente = new Button();
            SuspendLayout();
            // 
            // Siguiente
            // 
            Siguiente.Location = new Point(290, 334);
            Siguiente.Name = "Siguiente";
            Siguiente.Size = new Size(112, 34);
            Siguiente.TabIndex = 0;
            Siguiente.Text = "siguiente";
            Siguiente.UseVisualStyleBackColor = true;
            Siguiente.Click += Siguiente_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Siguiente);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button Siguiente;
    }
}
