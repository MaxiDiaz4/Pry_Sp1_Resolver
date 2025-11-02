namespace Pry_Sp1_Resolver
{
    partial class frmBienvenido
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
            LblBienvenida = new Label();
            SuspendLayout();
            // 
            // LblBienvenida
            // 
            LblBienvenida.AutoSize = true;
            LblBienvenida.Location = new Point(35, 75);
            LblBienvenida.Name = "LblBienvenida";
            LblBienvenida.Size = new Size(66, 15);
            LblBienvenida.TabIndex = 0;
            LblBienvenida.Text = "Bienvenido";
            LblBienvenida.Click += label1_Click;
            // 
            // frmBienvenido
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(398, 206);
            Controls.Add(LblBienvenida);
            Name = "frmBienvenido";
            Text = "Bienvenido";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblBienvenida;
    }
}