namespace ProyectoCriaturasCliente
{
    partial class FrmCliente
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
            btnConectar = new Button();
            btnJugadores = new Button();
            label1 = new Label();
            txtUsuario = new TextBox();
            btnDesconectar = new Button();
            SuspendLayout();
            // 
            // btnConectar
            // 
            btnConectar.Location = new Point(258, 50);
            btnConectar.Name = "btnConectar";
            btnConectar.Size = new Size(116, 29);
            btnConectar.TabIndex = 0;
            btnConectar.Text = "Conectar";
            btnConectar.UseVisualStyleBackColor = true;
            btnConectar.Click += btnConectar_Click;
            // 
            // btnJugadores
            // 
            btnJugadores.Location = new Point(19, 85);
            btnJugadores.Name = "btnJugadores";
            btnJugadores.Size = new Size(233, 31);
            btnJugadores.TabIndex = 1;
            btnJugadores.Text = "Jugadores";
            btnJugadores.UseVisualStyleBackColor = true;
            btnJugadores.Click += btnJugadores_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 15);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 2;
            label1.Text = "Usuario";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(19, 50);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(233, 27);
            txtUsuario.TabIndex = 3;
            // 
            // btnDesconectar
            // 
            btnDesconectar.Location = new Point(258, 87);
            btnDesconectar.Name = "btnDesconectar";
            btnDesconectar.Size = new Size(116, 29);
            btnDesconectar.TabIndex = 4;
            btnDesconectar.Text = "Desconectar";
            btnDesconectar.UseVisualStyleBackColor = true;
            btnDesconectar.Click += btnDesconectar_Click;
            // 
            // FrmCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(412, 162);
            Controls.Add(btnDesconectar);
            Controls.Add(txtUsuario);
            Controls.Add(label1);
            Controls.Add(btnJugadores);
            Controls.Add(btnConectar);
            Name = "FrmCliente";
            Text = "Principal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnConectar;
        private Button btnJugadores;
        private Label label1;
        private TextBox txtUsuario;
        private Button btnDesconectar;
    }
}
