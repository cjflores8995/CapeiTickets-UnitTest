using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace CT.UI.windows.Formularios
{
    public partial class FrmEditarPerfilUsuario : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["CapeiTicketsEntities"].ConnectionString;// @"Data Source=DESKTOP-D1K1SSR\MSSQLSERVER01;Initial Catalog=CapeiTickets;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True";
        private string telefonoAnterior;
        private byte[] contraseñaAnterior;

        public FrmEditarPerfilUsuario()
        {
            InitializeComponent();
        }

        private void FrmEditarPerfilUsuario_Load(object sender, EventArgs e)
        {
            // Cargar datos actuales del usuario
            CargarDatosUsuario();
        }

        private void CargarDatosUsuario()
        {
            int usuarioID = FrmLogIn.UsuarioID; // Obtén el ID del usuario logueado

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Telefono, ContraseñaHash FROM USUARIO WHERE UsuarioID = @usuarioID", con);
                    cmd.Parameters.AddWithValue("@usuarioID", usuarioID);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        telefonoAnterior = reader["Telefono"].ToString();
                        contraseñaAnterior = (byte[])reader["ContraseñaHash"];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos del usuario: " + ex.Message);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            int usuarioID = FrmLogIn.UsuarioID; // Obtén el ID del usuario logueado
            string nuevoTelefono = txtTelefonoActualizado.Text.Trim();
            string nuevaContraseña = txtContraseñaActualizada.Text.Trim();

            // Verificar si se dejaron ambos campos en blanco
            if (string.IsNullOrEmpty(nuevoTelefono) && string.IsNullOrEmpty(nuevaContraseña))
            {
                MessageBox.Show("No se han ingresado datos para actualizar.");
                return;
            }

            bool telefonoActualizado = false;
            bool contraseñaActualizada = false;

            // Actualizar solo los campos que tengan datos nuevos
            if (!string.IsNullOrEmpty(nuevoTelefono))
            {
                if (ActualizarTelefono(usuarioID, nuevoTelefono))
                {
                    telefonoActualizado = true;
                }
                else
                {
                    MessageBox.Show("Error al actualizar el teléfono.");
                }
            }

            if (!string.IsNullOrEmpty(nuevaContraseña))
            {
                if (ActualizarContraseña(usuarioID, nuevaContraseña))
                {
                    contraseñaActualizada = true;
                }
                else
                {
                    MessageBox.Show("Error al actualizar la contraseña.");
                }
            }

            // Mostrar mensajes según los campos actualizados
            if (telefonoActualizado && contraseñaActualizada)
            {
                MessageBox.Show("Ambos datos actualizados correctamente.");
            }
            else if (telefonoActualizado)
            {
                MessageBox.Show("Teléfono actualizado correctamente.");
            }
            else if (contraseñaActualizada)
            {
                MessageBox.Show("Contraseña actualizada correctamente.");
            }
            else
            {
                MessageBox.Show("No se han actualizado sus datos, debe agregar al menos un valor.");
            }

            // Limpiar campos después de la actualización
            Limpiar();
        }

        private bool ActualizarTelefono(int usuarioID, string nuevoTelefono)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE USUARIO SET Telefono = @telefono WHERE UsuarioID = @usuarioID", con);
                    cmd.Parameters.AddWithValue("@telefono", nuevoTelefono);
                    cmd.Parameters.AddWithValue("@usuarioID", usuarioID);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el teléfono: " + ex.Message);
                return false;
            }
        }

        private bool ActualizarContraseña(int usuarioID, string nuevaContraseña)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE USUARIO SET ContraseñaHash = @contrasena WHERE UsuarioID = @usuarioID", con);
                    cmd.Parameters.AddWithValue("@contrasena", HashPassword(nuevaContraseña));
                    cmd.Parameters.AddWithValue("@usuarioID", usuarioID);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar la contraseña: " + ex.Message);
                return false;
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

        private void Limpiar()
        {
            txtTelefonoActualizado.Text = "";
            txtContraseñaActualizada.Text = "";
        }
    }
}
