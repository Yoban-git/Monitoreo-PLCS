using Entidades;
using Negocio.Services.Authentication;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Globo.Authentication
{
    public partial class AuthForm : Form
    {
        private readonly AuthService _authService = new AuthService();
        public AuthForm()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            string userInput = txtUsuario.Text.Trim();
            string password = txtPassword.Text.Trim();

            Resultado resultado = _authService.VerificarCierre(userInput, password);

            if (resultado.Exitoso)
            {
                MessageBox.Show(resultado.Mensaje, "Cerrando Programa...", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Application.Exit(); // cierra toda la aplicación
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}