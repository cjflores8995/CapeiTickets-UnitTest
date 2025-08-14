using CT.Dominio.Modelo.Entidades;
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
    public partial class FrmCategoria : Form
    {
        private CategoriaController servicio;
        private CategoriaVistaModelo categoriaVM;
        public FrmCategoria()
        {
            InitializeComponent();
            servicio = new CategoriaController();
            categoriaVM = new CategoriaVistaModelo();
            listarDatos();
            dgwCategoria.SelectionChanged += dgwCategoria_SelectionChanged;
        }

        public void listarDatos()
        {
            dgwCategoria.DataSource = servicio.ListarTodo();
        }

        public void InsertarCategoria()
        {
            if (chkEstado.Checked)
            {
                categoriaVM.estadoCategoria = 1;

            }
            else
            {
                categoriaVM.estadoCategoria = 0;
            }
            categoriaVM.nombre = txtNombre.Text;
            categoriaVM.descripcionCategoria = txtDescripcion.Text;

            if (string.IsNullOrEmpty(categoriaVM.nombre))
            {
                MessageBox.Show("Por favor:Ingrese el nombre de la categoria.");
            }
            else
            {
                if (servicio.InsertarCategoria(categoriaVM))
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
            txtDescripcion.Text = "";
            chkEstado.Checked = false;
            txtCategoriaID.Text = "";
            listarDatos();
        }
        public void EliminarCategoria()
        {
            if (dgwCategoria.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgwCategoria.SelectedRows[0].Cells["CategoriaID"].Value);

                DialogResult result = MessageBox.Show("¿Estás seguro de que deseas eliminar esta categoria?", "Confirmar eliminación", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        servicio.EliminarCategoria(id);
                        MessageBox.Show("Categoria eliminada correctamente.");
                        listarDatos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar la categoria: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una categoria para eliminar.");
            }
        }

        public void ActualizarCategoria()
        {
            if (int.TryParse(txtCategoriaID.Text, out int CategoriaID))
            {
                CategoriaVistaModelo categoriaVistaModelo = new CategoriaVistaModelo
                {
                    categoriaID = CategoriaID,
                    nombre = txtNombre.Text,
                    descripcionCategoria = txtDescripcion.Text,
                    estadoCategoria = chkEstado.Checked ? 1 : 0
                };

                bool resultado = servicio.ActualizarCategoria(categoriaVistaModelo);

                if (resultado)
                {
                    MessageBox.Show("Categoria actualizada con éxito.");
                    listarDatos(); // Recargar la lista de especialidades
                    limpiar();
                }
                else
                {
                    MessageBox.Show("Error al actualizar la categoria.");
                }
            }
            else
            {
                MessageBox.Show("Seleccione una categoria válido para actualizar.");
            }
        }

        private void dgwCategoria_SelectionChanged(object sender, EventArgs e)
        {
            if (dgwCategoria.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgwCategoria.SelectedRows[0];
                txtCategoriaID.Text = row.Cells["categoriaID"].Value.ToString();
                txtNombre.Text = row.Cells["nombre"].Value.ToString();
                txtDescripcion.Text = row.Cells["descripcionCategoria"].Value.ToString();
                chkEstado.Checked = (int)row.Cells["estadoCategoria"].Value == 1;
            }
        }
        private void btnInsertar_Click_1(object sender, EventArgs e)
        {
            InsertarCategoria();
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            ActualizarCategoria();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarCategoria();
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
