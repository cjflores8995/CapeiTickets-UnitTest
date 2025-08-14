using CT.Dominio.Modelo.Abstracciones;
using CT.Dominio.Modelo.Entidades;
using CT.Infraestructura.AccesoDatos.Repositorio.Implementaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.App.Aplicacion.ClaseServicio
{
    public class TicketServicio
    {
        readonly ITicketRepositorio ticketRepositorio;
        readonly ISolucion_TicketRepositorio solucionTicketRepositorio;
        public TicketServicio()
        {
            ticketRepositorio = new TicketRepositorioImpl();
            solucionTicketRepositorio = new Solucion_TicketRepositorioImpl();
        }
        public void insertarTicket(TICKET nuevoTicket)
        {
            try
            {
                ticketRepositorio.Agregar(nuevoTicket);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede insertar Registrar ", ex);
            }
        }

        public void modificarTicket(TICKET actualizarTicket)
        {
            try
            {
                ticketRepositorio.Modificar(actualizarTicket);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede actualizar el registro ", ex);
            }
        }

        public void eliminarTicket(int TicketID)
        {
            try
            {
                ticketRepositorio.Eliminar(TicketID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede eliminar el registro ", ex);
            }
        }

        public IEnumerable<TICKET> ListarTodo()
        {
            try
            {
                return ticketRepositorio.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede insertar Registrar ", ex);
            }
        }

        public TICKET buscarPorID(int id)
        {
            try
            {
                return ticketRepositorio.buscarPorID(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo encontrar el registro", ex);
            }
        }

        public TICKET buscarPorFechaCreacion(DateTime FecCrea)
        {
            try
            {
                return ticketRepositorio.buscarPorFechaCreacion(FecCrea);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo encontrar el registro", ex);
            }
        }

        public IEnumerable<TICKET> ListarPorUsuario(int usuarioID)
        {
            try
            {
                return ticketRepositorio.GetAll().Where(t => t.UsuarioID == usuarioID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar tickets por usuario", ex);
            }
        }

        public IEnumerable<SOLUCION_TICKET> ListarSoluciones()
        {
            try
            {
                return solucionTicketRepositorio.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar soluciones de tickets", ex);
            }
        }

    }
}
