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
    public partial class FrmPrioridad : Form
    {
        private PrioridadController servicio;
        private PrioridadVistaModelo prioridadVM;
        public FrmPrioridad()
        {
            InitializeComponent();
            servicio = new PrioridadController();
            prioridadVM = new PrioridadVistaModelo();
            listarDatos();
            dgwPrioridad.SelectionChanged += dgwPrioridad_SelectionChanged;
        }

        public void listarDatos()
        {
            dgwPrioridad.DataSource = servicio.ListarTodo();
        }

        public void InsertarPrioridad()
        {
            if (chkEstado.Checked)
            {
                prioridadVM.estadoPrioridad = 1;
            }
            else
            {
                prioridadVM.estadoPrioridad = 0;
            }

            prioridadVM.tipo = txtTipo.Text;
            prioridadVM.descripcionPrioridad = txtDescripcion.Text;

            if (string.IsNullOrEmpty(prioridadVM.tipo)) 
            {
                MessageBox.Show("Por favor:Ingrese el tipo de prioridad.");
            }
            else
            {
                if (servicio.InsertarPrioridad(prioridadVM))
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
            txtTipo.Text = "";
            txtDescripcion.Text = "";
            chkEstado.Checked = false;
            txtPrioridadID.Text = "";
            listarDatos();

        }
        public void EliminarPrioridad()
        {
            if (dgwPrioridad.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgwPrioridad.SelectedRows[0].Cells["PrioridadID"].Value);

                DialogResult result = MessageBox.Show("¿Estás seguro de que deseas eliminar esta prioridad?", "Confirmar eliminación", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        servicio.EliminarPrioridad(id);
                        MessageBox.Show("Prioridad eliminada correctamente.");
                        listarDatos();
                        limpiar();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar la Prioridad: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una prioridad para eliminar.");
            }
        }

        public void ActualizarPrioridad()
        {
            if (int.TryParse(txtPrioridadID.Text, out int PrioridadID))
            {
                PrioridadVistaModelo prioridadVistaModelo = new PrioridadVistaModelo
                {
                    prioridadID = PrioridadID,
                    tipo = txtTipo.Text,
                    descripcionPrioridad = txtDescripcion.Text,
                    estadoPrioridad = chkEstado.Checked ? 1 : 0
                };

                bool resultado = servicio.ActualizarPrioridad(prioridadVistaModelo);

                if (resultado)
                {
                    MessageBox.Show("Priorirdad actualizada con éxito.");
                    listarDatos(); 
                    limpiar();
                }
                else
                {
                    MessageBox.Show("Error al actualizar la prioridad.");
                }
            }
            else
            {
                MessageBox.Show("Seleccione una prioridad válido para actualizar.");
            }
        }

        private void dgwPrioridad_SelectionChanged(object sender, EventArgs e)
        {
            if (dgwPrioridad.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgwPrioridad.SelectedRows[0];
                txtPrioridadID.Text = row.Cells["prioridadID"].Value.ToString();
                txtTipo.Text = row.Cells["tipo"].Value.ToString();
                txtDescripcion.Text = row.Cells["descripcionPrioridad"].Value.ToString();
                chkEstado.Checked = (int)row.Cells["estadoPrioridad"].Value == 1;
            }
        }

        private void btnInsertar_Click_1(object sender, EventArgs e)
        {
            InsertarPrioridad();
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            ActualizarPrioridad();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarPrioridad();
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
