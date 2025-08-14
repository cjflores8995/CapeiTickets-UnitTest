using CT.App.Aplicacion.ClaseServicio;
using CT.Dominio.Modelo.Abstracciones;
using CT.Dominio.Modelo.Entidades;
using CT.UI.windows.Controladores;
using CT.UI.windows.VistaModelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CT.UI.windows.Formularios
{
    public partial class FrmTicketsPendiente : Form
    {
        private TicketVistaModelo ticketVM;
        private TicketController servicio;
        private UsuarioController usuarioServicio;
        private PrioridadController prioridadServicio;
        private CategoriaController categoriaServicio;
        private PrioridadServicio PrioridadS;

        public FrmTicketsPendiente()
        {
            servicio = new TicketController();
            ticketVM = new TicketVistaModelo();
            usuarioServicio = new UsuarioController();
            prioridadServicio = new PrioridadController();
            categoriaServicio = new CategoriaController();
            PrioridadS = new PrioridadServicio();

            InitializeComponent();

            dtgTicketsPendientes.SelectionChanged += dtgTicketsPendientes_SelectionChanged;

            Load += FrmTicketsPendiente_Load;

            MostrarTicketsPendientes();
            CargarPrioridades();
        }

        private void FrmTicketsPendiente_Load(object sender, EventArgs e)
        {
            MostrarTicketsPendientes();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LimpiarDataGridView()
        {
            dtgTicketsPendientes.DataSource = null;
            dtgTicketsPendientes.Rows.Clear();
            dtgTicketsPendientes.Columns.Clear();
        }

        private void MostrarTicketsPendientes()
        {
            LimpiarDataGridView();

            try
            {
                var tickets = servicio.ListarTodo();
                var usuarios = usuarioServicio.ListarTodo();
                var prioridades = prioridadServicio.ListarTodo();
                var categorias = categoriaServicio.ListarTodo();

                var query = from ticket in tickets
                            join usuario in usuarios on ticket.usuarioID equals usuario.usuarioID
                            join prioridad in prioridades on ticket.prioridadID equals prioridad.prioridadID
                            join categoria in categorias on ticket.categoriaID equals categoria.categoriaID
                            where ticket.estadoTicket == 1
                            select new
                            {
                                ticketID = ticket.ticketID,
                                fechaCreacion = ticket.fechaCreacion,
                                descripcionTicket = ticket.descripcionTicket,
                                tipo = prioridad.tipo,
                                nombre = categoria.nombre,
                                nombres = usuario.nombres,
                                apellidos = usuario.apellidos,
                                correo = usuario.correo,
                                telefono = usuario.telefono,
                                nickUsuario = usuario.nickUsuario,
                            };

                dtgTicketsPendientes.DataSource = query.ToList();

                dtgTicketsPendientes.Columns["ticketID"].HeaderText = "ID de Ticket";
                dtgTicketsPendientes.Columns["fechaCreacion"].HeaderText = "Fecha de Creacion";
                dtgTicketsPendientes.Columns["descripcionTicket"].HeaderText = "Descripcion del Ticket";
                dtgTicketsPendientes.Columns["tipo"].HeaderText = "Tipo de Prioridad";
                dtgTicketsPendientes.Columns["nombre"].HeaderText = "Nombre de la categoria";
                dtgTicketsPendientes.Columns["nombres"].HeaderText = "Nombres";
                dtgTicketsPendientes.Columns["apellidos"].HeaderText = "Apellidos";
                dtgTicketsPendientes.Columns["correo"].HeaderText = "Correo Electrónico";
                dtgTicketsPendientes.Columns["telefono"].HeaderText = "Teléfono";
                dtgTicketsPendientes.Columns["nickUsuario"].HeaderText = "Nombre de Usuario";

            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar tickets con detalles", ex);
            }
        }

        private void btnSolucion_Click(object sender, EventArgs e)
        {
            if (dtgTicketsPendientes.SelectedRows.Count > 0)
            {
                // Obtener el ticket seleccionado
                var ticketSeleccionado = dtgTicketsPendientes.SelectedRows[0].DataBoundItem as dynamic; // Usa dynamic para manejar el tipo anónimo

                if (ticketSeleccionado != null)
                {
                    var ticketVM = new TicketVistaModelo
                    {
                        ticketID = ticketSeleccionado.ticketID,
                        descripcionTicket = ticketSeleccionado.descripcionTicket,
                        estadoTicket = 1 // Asumimos que es un ticket pendiente
                    };

                    FrmSolucionTicket frmSolucion = new FrmSolucionTicket
                    {
                        ticketVM = ticketVM
                    };
                    frmSolucion.ShowDialog();

                    // Refrescar el DataGridView después de cerrar el formulario de solución
                    MostrarTicketsPendientes();
                }
            }
            else
            {
                MessageBox.Show("Seleccione un ticket para resolver.", "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CargarPrioridades()
        {
            var prioridades = PrioridadS.ObtenerPrioridadesPorEstado(); // Usamos el nuevo método
            cmbPrioridad.DataSource = prioridades;
        }

        private void FrmTicketsPendiente_Load_1(object sender, EventArgs e)
        {
            CargarPrioridades();
        }

        public void Limpiar()
        {
            cmbPrioridad.SelectedIndex = 0;
        }

        public void ActualizarPrioridad()
        {
            if (dtgTicketsPendientes.SelectedRows.Count > 0)
            {
                var ticketID = (int)dtgTicketsPendientes.SelectedRows[0].Cells["ticketID"].Value;
                var nuevaPrioridad = cmbPrioridad.SelectedItem.ToString();

                // Actualizar la prioridad en la base de datos
                servicio.ActualizarPrioridad(ticketID, nuevaPrioridad);

                // Refrescar el DataGridView
                MessageBox.Show("Prioridad Establecida con exito");
                MostrarTicketsPendientes();
            }
            else
            {
                MessageBox.Show("Seleccione un ticket para actualizar la prioridad.", "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPrioridad_Click(object sender, EventArgs e)
        {
            ActualizarPrioridad();
        }

        private void dtgTicketsPendientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgTicketsPendientes.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dtgTicketsPendientes.SelectedRows[0];
                cmbPrioridad.Text = row.Cells["Tipo"].Value.ToString();
            }
            else
            {
                cmbPrioridad.SelectedIndex = -1; // Limpiamos el ComboBox si no hay fila seleccionada
            }

        }
    }
}
