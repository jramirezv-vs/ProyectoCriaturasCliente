namespace ProyectoCriaturasCliente
{
    partial class FrmJugador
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
            grdJugadores = new DataGridView();
            btnCrearJugador = new Button();
            ((System.ComponentModel.ISupportInitialize)grdJugadores).BeginInit();
            SuspendLayout();
            // 
            // grdJugadores
            // 
            grdJugadores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdJugadores.Location = new Point(23, 181);
            grdJugadores.Name = "grdJugadores";
            grdJugadores.RowHeadersWidth = 51;
            grdJugadores.Size = new Size(755, 242);
            grdJugadores.TabIndex = 0;
            grdJugadores.CellContentClick += grdJugadores_CellContentClick;
            // 
            // btnCrearJugador
            // 
            btnCrearJugador.Location = new Point(671, 133);
            btnCrearJugador.Name = "btnCrearJugador";
            btnCrearJugador.Size = new Size(94, 29);
            btnCrearJugador.TabIndex = 1;
            btnCrearJugador.Text = "Crear";
            btnCrearJugador.UseVisualStyleBackColor = true;
            btnCrearJugador.Click += btnCrearJugador_Click;
            // 
            // FrmJugador
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCrearJugador);
            Controls.Add(grdJugadores);
            Name = "FrmJugador";
            Text = "FrmJugador";
            ((System.ComponentModel.ISupportInitialize)grdJugadores).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView grdJugadores;
        private Button btnCrearJugador;
    }
}