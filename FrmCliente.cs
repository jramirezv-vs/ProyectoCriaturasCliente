namespace ProyectoCriaturasCliente
{
    public partial class FrmCliente : Form
    {
        public FrmCliente()
        {
            InitializeComponent();
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            ComunicacionTCPCliente.Conectar();
            var respuesta = ComunicacionTCPCliente.EnviarSolicitud<bool>("Jugador.Login", txtUsuario.Text);
            if (respuesta.Exito)
                MessageBox.Show("Usuario conectado correctamente.");
            else
                MessageBox.Show(String.Format("Usuario no conectado. {0}", respuesta.Error));
        }

        private void btnJugadores_Click(object sender, EventArgs e)
        {
            FrmJugador frmJugador = new FrmJugador();
            frmJugador.ShowDialog();
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            ComunicacionTCPCliente.Logout(txtUsuario.Text);
            ComunicacionTCPCliente.Desconectar();

            MessageBox.Show("Sesión finalizada correctamente");
        }
    }
}
