using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Globo.MonitoreoPLC
{
    public partial class MonitorPLCForm : Form
    {
        private readonly int _idPLC;
        private readonly string _ipPLC;

        public MonitorPLCForm(int idPLC, string ipPLC)
        {
            InitializeComponent();
            _idPLC = idPLC;
            _ipPLC = ipPLC;
            this.Text = $"PLC {_idPLC}";
            lblAviso.Text = $"Monitor PLC {_ipPLC}";
        }

        public void MostrarLecturas(List<string> lecturas)
        {
            // Si se llama desde otro hilo, redirige al hilo de la UI
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => MostrarLecturas(lecturas)));
                return;
            }

            // BeginUpdate/EndUpdate evita parpadeo visual mientras se actualiza
            listBoxLecturas.BeginUpdate();
            listBoxLecturas.Items.Clear();

            foreach (var lectura in lecturas)
                listBoxLecturas.Items.Add(lectura);

            listBoxLecturas.EndUpdate();
        }
    }
}
