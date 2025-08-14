using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace CT.UI.windows.Formularios
{
    public partial class FrmRecuperarContrasena : Form
    {
        private string connectionString = @"Data Source=DESKTOP-D1K1SSR\MSSQLSERVER01;Initial Catalog=CapeiTickets;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

        public FrmRecuperarContrasena()
        {
            InitializeComponent();
        }

        private bool UsuarioExiste(string usuario)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM USUARIO WHERE NickUsuario = @usuario";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        private string ObtenerCodigoUsuario(string usuario)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT Codigo FROM USUARIO WHERE NickUsuario = @usuario";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    return (string)cmd.ExecuteScalar();
                }
            }
        }

        private void ActualizarContrasena(string usuario, string nuevaContrasena)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "UPDATE USUARIO SET ContraseñaHash = @nuevaContrasena WHERE NickUsuario = @usuario";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@nuevaContrasena", HashPassword(nuevaContrasena));
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private byte[] HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                return sha256.ComputeHash(bytes);
            }
        }

        private void btnRecuperar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string codigoIngresado = txtCodigo.Text;

            if (UsuarioExiste(usuario))
            {
                string codigoReal = ObtenerCodigoUsuario(usuario);
                if (codigoIngresado == codigoReal)
                {
                    string nuevaContrasena = GenerarContrasenaTemporal();
                    ActualizarContrasena(usuario, nuevaContrasena);
                    MessageBox.Show($"Tu nueva contraseña temporal es: {nuevaContrasena}\nPor favor, cámbiala después de iniciar sesión.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("El código de verificación no es correcto.");
                }
            }
            else
            {
                MessageBox.Show("El usuario no existe en el sistema.");
            }
        }

        private string GenerarContrasenaTemporal()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 5)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
