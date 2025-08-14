using CT.App.Aplicacion.ClaseServicio;
using CT.Dominio.Modelo.Entidades;
using CT.UI.windows.Controladores;
using CT.UI.windows.VistaModelos;
using System;
using System.Windows.Forms;

namespace CT.UI.windows.Formularios
{
    public partial class FrmSolucionTicket : Form
    {
        private Solucion_TicketController servicio;
        private TicketController ticketServicio;
        public TicketVistaModelo ticketVM;
        private Solucion_TicketVistaModelo solucionVM;

        public FrmSolucionTicket()
        {
            servicio = new Solucion_TicketController();
            ticketServicio = new TicketController();
            ticketVM = new TicketVistaModelo();
            solucionVM = new Solucion_TicketVistaModelo();
            InitializeComponent();

            MostrarInformacionTicket();

            Load += FrmSolucionTicket_Load;


        }

        private void FrmSolucionTicket_Load(object sender, EventArgs e)
        {
            if (solucionVM != null)
            {
                txtDescripcion.Text = solucionVM.solucion;
            }

            MostrarInformacionTicket();
            
        }

        public void Limpiar()
        {
            txtDescripcion.Text = string.Empty;
        }

        public void CrearSolucionTicket()
        {
            try
            {
                if (ticketVM == null || ticketVM.ticketID == 0)
                {
                    MessageBox.Show("No se ha seleccionado un ticket válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var nuevaSolucion = new Solucion_TicketVistaModelo
                {
                    ticketID = ticketVM.ticketID,
                    solucion = txtDescripcion.Text,
                    estadoSolucion = 1
                };

                // Insertar la solución del ticket utilizando el servicio
                if (servicio.InsertarSolucion(nuevaSolucion))
                {
                    MessageBox.Show("Solución guardada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Limpiar();

                    ticketServicio.CerrarTicket(ticketVM.ticketID);
                }
                else
                {
                    MessageBox.Show("Error al guardar la solución del ticket.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                this.DialogResult = DialogResult.OK; // Indicar que todo salió bien
                this.Close(); // Cerrar el formulario de solución
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear la solución del ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            CrearSolucionTicket();
        }

        private void LimpiarDataGridView()
        {
            dtgTicketDetalle.DataSource = null;
            dtgTicketDetalle.Rows.Clear();
            dtgTicketDetalle.Columns.Clear();
        }

        private void MostrarInformacionTicket()
        {
            LimpiarDataGridView();

            dtgTicketDetalle.Columns.Add("ticketID", "ID del Ticket seleccionado");
            dtgTicketDetalle.Columns.Add("descripcionTicket", "Descripción del Ticket seleccionado");

            if (ticketVM != null)
            {
                dtgTicketDetalle.Rows.Add(ticketVM.ticketID, ticketVM.descripcionTicket);
            }

        }
    }
}
