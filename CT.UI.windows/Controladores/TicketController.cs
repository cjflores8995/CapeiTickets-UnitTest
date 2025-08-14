using CT.App.Aplicacion.ClaseServicio;
using CT.Dominio.Modelo.Abstracciones;
using CT.Dominio.Modelo.Entidades;
using CT.UI.windows.VistaModelos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.UI.windows.Controladores
{
    public class TicketController
    {
        private TicketServicio servicio;

        public TicketController()
        {
            servicio = new TicketServicio();
        }
        public bool ActualizarTicket(TicketVistaModelo nuevoTicketVistaModelo)
        {
            TICKET nuevoTicket = new TICKET();
            try
            {
                nuevoTicket.FechaCreacion = nuevoTicketVistaModelo.fechaCreacion;
                nuevoTicket.Tema = nuevoTicketVistaModelo.tema;
                nuevoTicket.DescripcionTicket = nuevoTicketVistaModelo.descripcionTicket;
                nuevoTicket.EstadoTicket = nuevoTicketVistaModelo.estadoTicket;
                nuevoTicket.TicketID = nuevoTicketVistaModelo.ticketID;
                nuevoTicket.CategoriaID = nuevoTicketVistaModelo.categoriaID;
                nuevoTicket.UsuarioID = nuevoTicketVistaModelo.usuarioID;
                nuevoTicket.PrioridadID = nuevoTicketVistaModelo.prioridadID;
                servicio.modificarTicket(nuevoTicket);
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }
        public void CerrarTicket(int ticketID)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CapeiTicketsEntities"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE Ticket SET EstadoTicket = 0 WHERE TicketID = @TicketID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@TicketID", ticketID);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public bool InsertarTicket(TicketVistaModelo nuevoTicketVistaModelo)
        {
            TICKET nuevoTicket = new TICKET();
            try
            {
                nuevoTicket.FechaCreacion = nuevoTicketVistaModelo.fechaCreacion;
                nuevoTicket.Tema = nuevoTicketVistaModelo.tema;
                nuevoTicket.DescripcionTicket = nuevoTicketVistaModelo.descripcionTicket;
                nuevoTicket.EstadoTicket = nuevoTicketVistaModelo.estadoTicket;
                nuevoTicket.TicketID = nuevoTicketVistaModelo.ticketID;
                nuevoTicket.CategoriaID = nuevoTicketVistaModelo.categoriaID;
                nuevoTicket.UsuarioID = nuevoTicketVistaModelo.usuarioID;
                nuevoTicket.PrioridadID = nuevoTicketVistaModelo.prioridadID;
                servicio.insertarTicket(nuevoTicket);
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public IEnumerable<TicketVistaModelo> ListarTodo()
        {
            var ticket = servicio.ListarTodo();
            return ticket.Select(e => new TicketVistaModelo
            {
                ticketID = e.TicketID,
                categoriaID = e.CategoriaID,
                usuarioID = e.UsuarioID,
                prioridadID = e.PrioridadID,
                fechaCreacion = e.FechaCreacion,
                tema = e.Tema,
                descripcionTicket = e.DescripcionTicket,
                estadoTicket = e.EstadoTicket,
            }).ToList();
        }

        public bool EliminarTicket(int id)
        {
            try
            {
                servicio.eliminarTicket(id);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public IEnumerable<TicketVistaModelo> ListarPorUsuario(int usuarioID)
        {
            var ticketsFiltrados = servicio.ListarPorUsuario(usuarioID);
            return ticketsFiltrados.Select(e => new TicketVistaModelo
            {
                ticketID = e.TicketID,
                categoriaID = e.CategoriaID,
                usuarioID = e.UsuarioID,
                prioridadID = e.PrioridadID,
                fechaCreacion = e.FechaCreacion,
                tema = e.Tema,
                descripcionTicket = e.DescripcionTicket,
                estadoTicket = e.EstadoTicket,
            }).ToList();
        }

        public IEnumerable<Solucion_TicketVistaModelo> ListarSoluciones()
        {
            var soluciones = servicio.ListarSoluciones();
            return soluciones.Select(s => new Solucion_TicketVistaModelo
            {
                ticketID = s.TicketID,
                solucion = s.Solucion,
                estadoSolucion = s.EstadoSolucion
            }).ToList();
        }

        public void ActualizarPrioridad(int ticketID, string nuevaPrioridad)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CapeiTicketsEntities"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE Ticket SET PrioridadID = (SELECT PrioridadID FROM Prioridad WHERE Tipo = @Tipo) WHERE TicketID = @TicketID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Tipo", nuevaPrioridad);
                command.Parameters.AddWithValue("@TicketID", ticketID);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }


    }
}
