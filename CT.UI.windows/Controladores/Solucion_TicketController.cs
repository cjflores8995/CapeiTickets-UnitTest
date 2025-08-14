using CT.App.Aplicacion.ClaseServicio;
using CT.Dominio.Modelo.Entidades;
using CT.UI.windows.VistaModelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.UI.windows.Controladores
{
    public class Solucion_TicketController
    {
        private Solucion_TicketServicio servicio;

        public Solucion_TicketController()
        {
            servicio = new Solucion_TicketServicio();
        }
        public bool ActualizarSolucion(Solucion_TicketVistaModelo nuevaSolucionVistaModelo)
        {
            SOLUCION_TICKET nuevaSolucion = new SOLUCION_TICKET();
            try
            {
                nuevaSolucion.Solucion = nuevaSolucionVistaModelo.solucion;
                nuevaSolucion.EstadoSolucion = nuevaSolucionVistaModelo.estadoSolucion;
                nuevaSolucion.TicketID = nuevaSolucionVistaModelo.ticketID;
                nuevaSolucion.SolucionTicketID = nuevaSolucionVistaModelo.solucionTicketID;
                servicio.modificarSolucion(nuevaSolucion);
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public bool InsertarSolucion(Solucion_TicketVistaModelo nuevaSolucionVistaModelo)
        {
            SOLUCION_TICKET nuevaSolucion = new SOLUCION_TICKET();
            try
            {
                nuevaSolucion.Solucion = nuevaSolucionVistaModelo.solucion;
                nuevaSolucion.EstadoSolucion = nuevaSolucionVistaModelo.estadoSolucion;
                nuevaSolucion.TicketID = nuevaSolucionVistaModelo.ticketID;

                // Utiliza el método correcto para insertar la solución en el servicio
                servicio.insertarSolucion(nuevaSolucion);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }


        public IEnumerable<Solucion_TicketVistaModelo> ListarTodo()
        {
            var solucion = servicio.ListarTodo();
            return solucion.Select(e => new Solucion_TicketVistaModelo
            {
                solucionTicketID = e.SolucionTicketID,
                ticketID = e.TicketID,
                solucion = e.Solucion,
                estadoSolucion = e.EstadoSolucion,
            }).ToList();
        }

        public bool EliminarSolucion(int id)
        {
            try
            {
                servicio.eliminarSolucion(id);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }
    }
}
