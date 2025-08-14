using CT.UI.windows.Controladores;
using CT.UI.windows.VistaModelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CT.UI.windows.Formularios
{
    public partial class FrmTicketsIngresados : Form
    {
        private TicketController servicio;
        private TicketVistaModelo ticketVM;

        public FrmTicketsIngresados()
        {
            InitializeComponent();
            servicio = new TicketController();
            ticketVM = new TicketVistaModelo();
            dtgTicketsIngresados.CellContentClick += dtgTicketsIngresados_CellContentClick;
        }

        private void LimpiarDataGridView()
        {
            dtgTicketsIngresados.DataSource = null;
            dtgTicketsIngresados.Rows.Clear();
            dtgTicketsIngresados.Columns.Clear();
        }

        private void MostrarTicketsPorEstado(int estado)
        {
            LimpiarDataGridView();

            int usuarioID = FrmLogIn.ObtenerUsuarioID();
            var tickets = servicio.ListarPorUsuario(usuarioID)
                .Where(t => t.estadoTicket == estado)
                .GroupJoin(
                    servicio.ListarSoluciones(),
                    ticket => ticket.ticketID,
                    solucion => solucion.ticketID,
                    (ticket, soluciones) => new { ticket, solucion = soluciones.FirstOrDefault() }
                )
                .Select(ts => new TicketVistaModelo
                {
                    ticketID = ts.ticket.ticketID,
                    fechaCreacion = ts.ticket.fechaCreacion,
                    descripcionTicket = ts.ticket.descripcionTicket,
                    solucionTicket = ts.solucion != null ? ts.solucion.solucion : null,
                })
                .ToList();

            dtgTicketsIngresados.AutoGenerateColumns = false;

            DataGridViewTextBoxColumn colTicketID = new DataGridViewTextBoxColumn();
            colTicketID.DataPropertyName = "ticketID";
            colTicketID.HeaderText = "ID de Ticket";
            dtgTicketsIngresados.Columns.Add(colTicketID);

            DataGridViewTextBoxColumn colFechaCreacion = new DataGridViewTextBoxColumn();
            colFechaCreacion.DataPropertyName = "fechaCreacion";
            colFechaCreacion.HeaderText = "Fecha de Creación";
            dtgTicketsIngresados.Columns.Add(colFechaCreacion);

            DataGridViewTextBoxColumn colDescripcion = new DataGridViewTextBoxColumn();
            colDescripcion.DataPropertyName = "descripcionTicket";
            colDescripcion.HeaderText = "Descripción";
            dtgTicketsIngresados.Columns.Add(colDescripcion);

            if (estado == 0)
            {
                DataGridViewTextBoxColumn colSolucion = new DataGridViewTextBoxColumn();
                colSolucion.DataPropertyName = "solucionTicket";
                colSolucion.HeaderText = "Solución";
                dtgTicketsIngresados.Columns.Add(colSolucion);

            }

            dtgTicketsIngresados.DataSource = tickets;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPendientes_Click(object sender, EventArgs e)
        {
            MostrarTicketsPorEstado(1); // Mostrar tickets pendientes
        }

        private void btnResueltos_Click(object sender, EventArgs e)
        {
            MostrarTicketsPorEstado(0); // Mostrar tickets resueltos
        }


        private void dtgTicketsIngresados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
