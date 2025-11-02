namespace Pry_Sp1_Resolver
{
    partial class frmLogin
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
            LblUsuario = new Label();
            LblContraseña = new Label();
            LblModulo = new Label();
            txtUsuario = new TextBox();
            txtContraseña = new TextBox();
            lstModulo = new ComboBox();
            btnAceptar = new Button();
            BtnCancelar = new Button();
            SuspendLayout();
            // 
            // LblUsuario
            // 
            LblUsuario.AutoSize = true;
            LblUsuario.Location = new Point(60, 50);
            LblUsuario.Name = "LblUsuario";
            LblUsuario.Size = new Size(47, 15);
            LblUsuario.TabIndex = 0;
            LblUsuario.Text = "Usuario";
            // 
            // LblContraseña
            // 
            LblContraseña.AutoSize = true;
            LblContraseña.Location = new Point(60, 118);
            LblContraseña.Name = "LblContraseña";
            LblContraseña.Size = new Size(67, 15);
            LblContraseña.TabIndex = 1;
            LblContraseña.Text = "Contraseña";
            // 
            // LblModulo
            // 
            LblModulo.AutoSize = true;
            LblModulo.Location = new Point(60, 185);
            LblModulo.Name = "LblModulo";
            LblModulo.Size = new Size(49, 15);
            LblModulo.TabIndex = 2;
            LblModulo.Text = "Modulo";
            LblModulo.Click += label3_Click;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(166, 47);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(100, 23);
            txtUsuario.TabIndex = 3;
            txtUsuario.TextChanged += txtUsuario_TextChanged_1;
            // 
            // txtContraseña
            // 
            txtContraseña.Enabled = false;
            txtContraseña.Location = new Point(166, 118);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(100, 23);
            txtContraseña.TabIndex = 4;
            txtContraseña.TextChanged += txtContraseña_TextChanged_1;
            // 
            // lstModulo
            // 
            lstModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            lstModulo.Enabled = false;
            lstModulo.FormattingEnabled = true;
            lstModulo.Items.AddRange(new object[] { "Administracion", "Sistemas", "Compras", "Ventas" });
            lstModulo.Location = new Point(166, 182);
            lstModulo.Name = "lstModulo";
            lstModulo.Size = new Size(100, 23);
            lstModulo.TabIndex = 5;
            lstModulo.SelectedIndexChanged += lstModulo_SelectedIndexChanged_1;
            // 
            // btnAceptar
            // 
            btnAceptar.Enabled = false;
            btnAceptar.Location = new Point(325, 50);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 6;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += BtnAceptar_Click;
            // 
            // BtnCancelar
            // 
            BtnCancelar.Enabled = false;
            BtnCancelar.Location = new Point(325, 118);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(75, 23);
            BtnCancelar.TabIndex = 7;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            BtnCancelar.TextChanged += BtnCancelar_TextChanged;
            BtnCancelar.Click += BtnCancelar_Click;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(443, 450);
            Controls.Add(BtnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(lstModulo);
            Controls.Add(txtContraseña);
            Controls.Add(txtUsuario);
            Controls.Add(LblModulo);
            Controls.Add(LblContraseña);
            Controls.Add(LblUsuario);
            Name = "frmLogin";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblUsuario;
        private Label LblContraseña;
        private Label LblModulo;
        private TextBox txtUsuario;
        private TextBox txtContraseña;
        private ComboBox lstModulo;
        private Button btnAceptar;
        private Button BtnCancelar;
    }
}
