using Entidades;
using Globo.Authentication;
using Globo.MonitoreoPLC;
using Negocio.Services.PLC;
using Negocio.Services.Startup;
using Negocio.Services.TCPConexion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Globo
{
    public partial class Form1 : Form
    {
        //desabilitar bonton de cerrado de la barra de tareas
        // Constante del mensaje de cierre de Windows
        private const int WM_CLOSE = 0x0010;

        // Intercepta los mensajes de Windows
        protected override void WndProc(ref Message m)
        {
            // Si el mensaje es de cierre, lo ignoramos
            if (m.Msg == WM_CLOSE)
            {
                VerificarCierre();
                return;
            }

            base.WndProc(ref m);
        }


        int x, y;
        bool move = false;
        private readonly PLCsService _plcService = new PLCsService();
        //private NegocioStartupService _negocio = new NegocioStartupService();
        private NegocioTareaProgramada _negocio = new NegocioTareaProgramada();
        // Diccionario para manejar conexiones activas
        private Dictionary<int, PLCConexionService> conexionesActivas = new Dictionary<int, PLCConexionService>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarPLCs();
            timer1.Start();
            // Muestra el estado actual al abrir el form
            //chkInicioAutomatico.Checked = _negocio.VerificarInicioAutomatico();
            this.FormClosing += Form1_FormClosing;
        }
        //para limpiar hilos
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (var conexion in conexionesActivas.Values)
            {
                conexion.Desconectar();
            }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            InicializarConexiones();
        }
        private void CargarPLCs()
        {
            List<PLCs> lista = _plcService.ObtenerPLC();

            DGVPLCs.AutoGenerateColumns = false;
            DGVPLCs.Columns.Clear();

            DGVPLCs.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "Id",
                Name = "Id",
                Width = 40
            });

            DGVPLCs.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DireccionIP",
                HeaderText = "DireccionIP",
                Name = "DireccionIP"
            });

            DGVPLCs.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Estado",
                Name = "Estado"
            });
            DGVPLCs.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "N_registros",
                HeaderText = "N_registros",
                Name = "N_registros",
                Width = 70
            });

            DGVPLCs.DataSource = lista;
        }
        private void InicializarConexiones()
        {
            var lista = _plcService.ObtenerPLC();

            foreach (var plc in lista)
            {
                // Si ya existe una conexión activa para este PLC, lo ignoramos
                if (conexionesActivas.ContainsKey(plc.Id))
                    continue;

                var conexion = new PLCConexionService(plc);

                // Eventos que actualizan directamente la UI
                conexion.AsignarEventos(
                    mensaje => Console.WriteLine(mensaje), // logs opcionales
                    error => Console.WriteLine(error),
                    () => ActualizarEstadoEnUI(plc.Id, "Conectado"),
                    () => ActualizarEstadoEnUI(plc.Id, "Sin conexión")
                );

                // Guardamos la conexión en el diccionario
                conexionesActivas[plc.Id] = conexion;

                // Intentamos conectar (si falla, el propio servicio seguirá intentando)
                conexion.Conectar();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            VerificarCierre();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (DGVPLCs.CurrentRow == null) return;

            int idPLC = (int)DGVPLCs.CurrentRow.Cells["Id"].Value;
            string ipPLC = DGVPLCs.CurrentRow.Cells["DireccionIP"].Value.ToString();

            var monitorForm = new MonitorPLCForm(idPLC, ipPLC);
            monitorForm.Show();

            if (conexionesActivas.ContainsKey(idPLC))
            {
                var conexion = conexionesActivas[idPLC];

                // ✅ Suscribir con += para no perder eventos anteriores
                Action<List<string>> handler = (lecturas) => monitorForm.MostrarLecturas(lecturas);
                conexion.OnMensajes += handler;

                // ✅ Desuscribir cuando se cierre el monitor
                monitorForm.FormClosed += (s, args) => conexion.OnMensajes -= handler;
            }
        }

        private void chkInicioAutomatico_CheckedChanged(object sender, EventArgs e)
        {
            //bool resultado;

            //if (chkInicioAutomatico.Checked)
            //{
                // La ruta se obtiene aquí en Presentación y se pasa a Negocio
                // Comillas para rutas con espacios: "C:\Mi Carpeta\app.exe"
                // Quita las comillas \" de la ruta
            //    string ruta = System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName;
            //    resultado = _negocio.ActivarInicioAutomatico(ruta);
            //    MessageBox.Show(ruta);
                
            //}
            //else
            //{
            //    resultado = _negocio.DesactivarInicioAutomatico();
            //}

            //if (resultado)
            //    MessageBox.Show("Configuración guardada correctamente.");
            //else
            //    MessageBox.Show("Ocurrió un error al guardar la configuración.");
        }

        private void VerificarCierre()
        {
            DialogResult result = MessageBox.Show("¿Quieres cerrar el programa", "Advertencia", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                AuthForm authForm = new AuthForm();
                authForm.Show();
            }
        }
        private void ActualizarEstadoEnUI(int idPLC, string estado)
        {
            this.Invoke((MethodInvoker)delegate {
                foreach (DataGridViewRow row in DGVPLCs.Rows)
                {
                    if ((int)row.Cells["Id"].Value == idPLC)
                    {
                        row.Cells["Estado"].Value = estado;
                        break;
                    }
                }
            });
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            CargarPLCs();
        }

        private void PNNavbar_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            x = e.X;
            y = e.Y;
        }

        private void PNNavbar_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void PNNavbar_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - x, MousePosition.Y - y);
            }
        }
    }
}
