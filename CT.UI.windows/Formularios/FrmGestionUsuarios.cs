using CT.App.Aplicacion.ClaseServicio;
using CT.UI.windows.Controladores;
using CT.UI.windows.VistaModelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CT.UI.windows.Formularios
{
    public partial class FrmGestionUsuarios : Form
    {
        private UsuarioController servicio;
        private UsuarioVistaModelo usuarioVM;
        private RolServicio rolServicio;
        public FrmGestionUsuarios()
        {
            InitializeComponent();
            servicio = new UsuarioController();
            usuarioVM = new UsuarioVistaModelo();

            rolServicio = new RolServicio();

            listarDatos();
            dgvCentroUsuarios.SelectionChanged += dgvCentroUsuarios_SelectionChanged_1;
            this.dgvCentroUsuarios.DataError += new DataGridViewDataErrorEventHandler(dgvCentroUsuarios_DataError);

            Load += FrmGestionUsuarios_Load;
        }

        private void CargarRol()
        {
            var roles = rolServicio.ObtenerRol();
            cmbRol.DataSource = roles;
            cmbRol.DisplayMember = "NombreRol";
            cmbRol.ValueMember = "RolID";
        }

        private void FrmGestionUsuarios_Load(object sender, EventArgs e)
        {
            CargarRol();
        }

        public void listarDatos()
        {
            var usuarios = servicio.ListarTodo();
            var roles = rolServicio.ListarTodo();

            var usuariosConRol = from u in usuarios
                                 join r in roles on u.rolID equals r.RolID
                                 select new
                                 {
                                     UsuarioID = u.usuarioID,
                                     Nombres = u.nombres,
                                     Apellidos = u.apellidos,
                                     Correo = u.correo,
                                     Telefono = u.telefono,
                                     NickUsuario = u.nickUsuario,
                                     Codigo = u.codigo,
                                     EstadoUsuario = u.estadoUsuario,
                                     RolID = u.rolID,
                                     NombreRol = r.NombreRol
                                 };

            dgvCentroUsuarios.DataSource = usuariosConRol.ToList();

            // Personalizar los encabezados de las columnas
            dgvCentroUsuarios.Columns["UsuarioID"].HeaderText = "ID de Usuario";
            dgvCentroUsuarios.Columns["Nombres"].HeaderText = "Nombres";
            dgvCentroUsuarios.Columns["Apellidos"].HeaderText = "Apellidos";
            dgvCentroUsuarios.Columns["Correo"].HeaderText = "Correo Electrónico";
            dgvCentroUsuarios.Columns["Telefono"].HeaderText = "Teléfono";
            dgvCentroUsuarios.Columns["Codigo"].HeaderText = "Codigo Recuperacion";
            dgvCentroUsuarios.Columns["NickUsuario"].HeaderText = "Nombre de Usuario";
            dgvCentroUsuarios.Columns["EstadoUsuario"].HeaderText = "Estado";
            dgvCentroUsuarios.Columns["RolID"].HeaderText = "ID de Rol";
            dgvCentroUsuarios.Columns["NombreRol"].HeaderText = "Rol de Usuario";
        }



        public void InsertarUsuario()
        {
            if (chkEstado.Checked)
            {
                usuarioVM.estadoUsuario = 1;
            }
            else
            {
                usuarioVM.estadoUsuario = 0;
            }
            usuarioVM.nombres = txtNombres.Text;
            usuarioVM.apellidos = txtApellidos.Text;
            usuarioVM.correo = txtCorreo.Text;
            usuarioVM.telefono = txtTelefono.Text;
            usuarioVM.nickUsuario = txtNickUsuario.Text;
            usuarioVM.contraseñaHash = ComputeSha256Hash(txtContraseña.Text);
            usuarioVM.codigo = txtCodigo.Text;
            usuarioVM.rolID = (int)cmbRol.SelectedValue;
            usuarioVM.fechaCreacion = DateTime.Now;

            if (servicio.InsertarUsuario(usuarioVM))
            {
                MessageBox.Show("Registro Insertado Correctamente");
                listarDatos();
                limpiar();
            }
            else
            {
                MessageBox.Show("Error: No se Insertado registro, consulte a su Administrador");
            }
        }

        private byte[] ComputeSha256Hash(string rawData)
        {
            // Crear una instancia de SHA256
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Computar el hash - devuelve byte array
                return sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            }
        }


        private void limpiar()
        {
            txtID.Text = "";
            txtNombres.Text = "";
            txtApellidos.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            txtNickUsuario.Text = "";
            txtContraseña.Text = "";
            txtCodigo.Text = "";
            chkEstado.Checked = false;
            cmbRol.SelectedIndex = 0 ;
            listarDatos();

            txtNickUsuario.ReadOnly = false;
            txtCorreo.ReadOnly = false;

        }

        public void EliminarUsuario()
        {
            if (dgvCentroUsuarios.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvCentroUsuarios.SelectedRows[0].Cells["UsuarioID"].Value);

                DialogResult result = MessageBox.Show("¿Estás seguro de que deseas eliminar este usuario?", "Confirmar eliminación", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        servicio.EliminarUsuario(id);
                        MessageBox.Show("Usuario eliminada correctamente.");
                        listarDatos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar el usuario: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un usuario para eliminar.");
            }
        }

        public void ActualizarUsuario()
        {
            if (int.TryParse(txtID.Text, out int UsuarioID))
            {
                UsuarioVistaModelo usuarioVistaModelo = new UsuarioVistaModelo
                {
                    usuarioID = UsuarioID,
                    nombres = txtNombres.Text,
                    apellidos = txtApellidos.Text,
                    correo = txtCorreo.Text,
                    telefono = txtTelefono.Text,
                    nickUsuario = txtNickUsuario.Text,
                    contraseñaHash = ComputeSha256Hash(txtContraseña.Text),
                    codigo = txtCodigo.Text,
                    rolID = (int)cmbRol.SelectedValue,
                    estadoUsuario = chkEstado.Checked ? 1 : 0,
                    fechaCreacion = DateTime.Now
                };

                bool resultado = servicio.ActualizarUsuario(usuarioVistaModelo);

                if (resultado)
                {
                    MessageBox.Show("Usuario actualizado con éxito.");
                    listarDatos();
                    limpiar();
                }
                else
                {
                    MessageBox.Show("Error al actualizar el usuario.");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un usuario válido para actualizar.");
            }
        }


        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            InsertarUsuario();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarUsuario();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            ActualizarUsuario();
        }

        private void btnLimpiarCampos_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void dgvCentroUsuarios_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Se produjo un error al mostrar los datos. Por favor, verifique los datos de entrada.");
            e.ThrowException = false;
        }

        private void dgvCentroUsuarios_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dgvCentroUsuarios.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvCentroUsuarios.SelectedRows[0];
                txtID.Text = row.Cells["UsuarioID"].Value.ToString();
                txtNombres.Text = row.Cells["Nombres"].Value.ToString();
                txtApellidos.Text = row.Cells["Apellidos"].Value.ToString();
                txtCorreo.Text = row.Cells["Correo"].Value.ToString();
                txtTelefono.Text = row.Cells["Telefono"].Value.ToString();
                txtCodigo.Text = row.Cells["Codigo"].Value.ToString();
                txtNickUsuario.Text = row.Cells["NickUsuario"].Value.ToString();
                cmbRol.Text = row.Cells["NombreRol"].Value.ToString();
                chkEstado.Checked = (int)row.Cells["estadoUsuario"].Value == 1;

                txtNickUsuario.ReadOnly = true;
                txtCorreo.ReadOnly = true;
            }
        }
    }
}
