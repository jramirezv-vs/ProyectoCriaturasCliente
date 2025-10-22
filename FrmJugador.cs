using ProyectoCriaturasApp.Entidades;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoCriaturasCliente
{
    public partial class FrmJugador : Form
    {
        public FrmJugador()
        {
            InitializeComponent();
            var listaJugadores = ComunicacionTCPCliente.EnviarSolicitud<List<Jugador>>("Jugador.Listar", new { });
            grdJugadores.DataSource = listaJugadores.Datos;
        }

        private void btnCrearJugador_Click(object sender, EventArgs e)
        {
            var nuevoJugador = new Jugador
            {
                Nombre = "Luis Fernández",
                FechaNacimiento = new DateTime(1999, 10, 5),
                Nivel = "Novato",
                Cristales = 100,
                BatallasGanadas = 0
            };

            var respuestaCrear = ComunicacionTCPCliente.EnviarSolicitud<int>("Jugador.Crear", nuevoJugador);
            if (respuestaCrear.Exito)
                MessageBox.Show($"Jugador creado con ID: {respuestaCrear.Datos}","Jugador registrado correctamente.", MessageBoxButtons.OK,MessageBoxIcon.Information);
            else
                MessageBox.Show($"Se presentó un error a crear un jugador.", "Error al registrar", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void grdJugadores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
