using CT.UI.windows.Controladores;
using CT.UI.windows.VistaModelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CT.UI.windows.Formularios
{
    public partial class FrmRol : Form
    {
        private RolController servicio;
        private RolVistaModelo rolVM;
        public FrmRol()
        {
            InitializeComponent();
            servicio = new RolController();
            rolVM = new RolVistaModelo();
            listarDatos();
            dgwRol.SelectionChanged += dgwRol_SelectionChanged;
        }

        public void listarDatos()
        {
            dgwRol.DataSource = servicio.ListarTodo();
        }

        public void InsertarRol()
        {
            rolVM.nombreRol = txtNombre.Text;

            if (string.IsNullOrEmpty(rolVM.nombreRol))
            {
                MessageBox.Show("Por favor:Ingrese el nombre del rol.");
            }
            else
            {
                if (servicio.InsertarRol(rolVM))
                {
                    MessageBox.Show("Registro Insertado Correctamente");
                    listarDatos();
                    limpiar();
                }
                else
                {
                    MessageBox.Show("Error: No se insertó el registro. Consulte a su Administrador");
                }
            }

        }
        private void limpiar()
        {
            txtNombre.Text = "";
            txtRolID.Text = "";
            listarDatos();

        }
        public void EliminarRol()
        {
            if (dgwRol.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgwRol.SelectedRows[0].Cells["RolID"].Value);

                DialogResult result = MessageBox.Show("¿Estás seguro de que deseas eliminar este rol?", "Confirmar eliminación", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        servicio.EliminarRol(id);
                        MessageBox.Show("Rol eliminada correctamente.");
                        listarDatos();
                        limpiar();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar el rol: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un rol para eliminar.");
            }
        }

        public void ActualizarRol()
        {
            if (int.TryParse(txtRolID.Text, out int RolID))
            {
                RolVistaModelo rolVistaModelo = new RolVistaModelo
                {
                    rolID = RolID,
                    nombreRol = txtNombre.Text,
                };

                bool resultado = servicio.ActualizarRol(rolVistaModelo);

                if (resultado)
                {
                    MessageBox.Show("Rol actualizada con éxito.");
                    listarDatos();
                    limpiar();
                }
                else
                {
                    MessageBox.Show("Error al actualizar el rol.");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un rol válido para actualizar.");
            }
        }

        private void dgwRol_SelectionChanged(object sender, EventArgs e)
        {
            if (dgwRol.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgwRol.SelectedRows[0];
                txtRolID.Text = row.Cells["rolID"].Value.ToString();
                txtNombre.Text = row.Cells["nombreRol"].Value.ToString();
            }
        }
        private void btnInsertar_Click_1(object sender, EventArgs e)
        {
            InsertarRol();
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            ActualizarRol();
        }
        private void btnCerrar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }
    }
}
