using Newtonsoft.Json;
using ProyectoCriaturasApp.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoCriaturasCliente
{
    public class ComunicacionTCPCliente
    {
        private static TcpClient cliente;
        private static StreamReader lector;
        private static StreamWriter escritor;
        private static readonly object candado = new object();

        /// <summary>
        /// Establece la conexión con el servidor TCP.
        /// </summary>
        public static void Conectar()
        {
            cliente = new TcpClient("127.0.0.1", 30000);
            var flujo = cliente.GetStream();
            lector = new StreamReader(flujo, Encoding.UTF8, false, 1024, leaveOpen: false);
            escritor = new StreamWriter(flujo, Encoding.UTF8, 1024, leaveOpen: false)
            {
                AutoFlush = true
            };
        }

        /// <summary>
        /// Envía una solicitud genérica al servidor.
        /// </summary>
        public static (bool Exito, string Error, T Datos) EnviarSolicitud<T>(string metodo, object entidad)
        {
            var solicitud = new { Metodo = metodo, Entidad = entidad };
            /*{
                 "Metodo": "Jugador.Listar",
                 "Entidad": {}
           }*/
            var json = JsonConvert.SerializeObject(solicitud);

            lock (candado)
            {
                try
                {
                    escritor.WriteLine(json);
                    var respuesta = lector.ReadLine();

                    if (respuesta is null)
                        return (false, "Conexión cerrada por el servidor.", default);

                    var wrapper = JsonConvert.DeserializeObject<MensajeSocket<T>>(respuesta);
                    return (wrapper.Exito, wrapper.Error, wrapper.Datos);
                }
                catch (Exception ex)
                {
                    return (false, ex.Message, default);
                }
            }
        }

        /// <summary>
        /// Envía un mensaje de logout lógico al servidor (por ejemplo "Jugador.Logout").
        /// </summary>
        public static void Logout(string idJugador)
        {
            try
            {
                // Notificar al servidor que el jugador se desconecta
                EnviarSolicitud<bool>("Jugador.Logout", idJugador);
            }
            catch
            {
                // Ignorar si ya se cerró la conexión
            }
        }

        /// <summary>
        /// Cierra la conexión TCP y libera recursos.
        /// </summary>
        public static void Desconectar()
        {
            try
            {
                escritor?.Dispose();
                lector?.Dispose();
                cliente?.Close();
                cliente?.Dispose();
            }
            catch
            {
                // Ignorar errores al cerrar la conexión
            }
        }
    }
}
