using CT.App.Aplicacion.ClaseServicio;
using CT.UI.windows.Controladores;
using CT.UI.windows.VistaModelos;
using System;
using System.Linq;
using System.Windows.Forms;

namespace CT.UI.windows.Formularios
{
    public partial class FrmHistorialTickets : Form
    {
        private TicketController servicio;
        private TicketVistaModelo ticketVM;
        private UsuarioController usuarioServicio;
        private PrioridadController prioridadServicio;
        private CategoriaController categoriaServicio;

        public FrmHistorialTickets()
        {
            InitializeComponent();
            servicio = new TicketController();
            ticketVM = new TicketVistaModelo();
            usuarioServicio = new UsuarioController();
            prioridadServicio = new PrioridadController();
            categoriaServicio = new CategoriaController();
            MostrarHistorialTickets();
        }
        private void LimpiarDataGridView()
        {
            dgvHistorial.DataSource = null;
            dgvHistorial.Rows.Clear();
            dgvHistorial.Columns.Clear();
        }

        private void MostrarHistorialTickets()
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
                                EstadoTicket = ticket.estadoTicket,
                            };

                dgvHistorial.DataSource = query.ToList();

                dgvHistorial.Columns["ticketID"].HeaderText = "ID de Ticket";
                dgvHistorial.Columns["fechaCreacion"].HeaderText = "Fecha de Creacion";
                dgvHistorial.Columns["descripcionTicket"].HeaderText = "Descripcion del Ticket";
                dgvHistorial.Columns["tipo"].HeaderText = "Tipo de Prioridad";
                dgvHistorial.Columns["nombre"].HeaderText = "Nombre de la categoria";
                dgvHistorial.Columns["nombres"].HeaderText = "Nombres";
                dgvHistorial.Columns["apellidos"].HeaderText = "Apellidos";
                dgvHistorial.Columns["correo"].HeaderText = "Correo Electrónico";
                dgvHistorial.Columns["telefono"].HeaderText = "Teléfono";
                dgvHistorial.Columns["nickUsuario"].HeaderText = "Nombre de Usuario";
                dgvHistorial.Columns["estadoTicket"].HeaderText = "Estado del Ticket";

            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar tickets con detalles", ex);
            }
        }

        private void btnBuscarTickets_Click(object sender, EventArgs e)
        {
            string nickUsuario = txtNickUsuario.Text.Trim(); // Obtener el texto del cuadro de texto y limpiar espacios en blanco

            if (!string.IsNullOrEmpty(nickUsuario))
            {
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
                                where usuario.nickUsuario.Contains(nickUsuario) // Filtrar por el nickname del usuario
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
                                    EstadoTicket = ticket.estadoTicket,
                                };

                    dgvHistorial.DataSource = query.ToList();

                    // Restablecer los encabezados de las columnas como lo hiciste en MostrarHistorialTickets()

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar tickets: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Ingrese un nickname de usuario para realizar la búsqueda.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            MostrarHistorialTickets();
        }
    }
}
