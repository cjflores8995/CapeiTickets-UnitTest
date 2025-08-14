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
    public class Solucion_TicketServicio
    {
        readonly ISolucion_TicketRepositorio solucionRepositorio;
        public Solucion_TicketServicio()
        {
            solucionRepositorio = new Solucion_TicketRepositorioImpl();
        }
        public void insertarSolucion(SOLUCION_TICKET nuevaSolucion)
        {
            try
            {
                solucionRepositorio.Agregar(nuevaSolucion);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede insertar Registrar ", ex);
            }
        }

        public void modificarSolucion(SOLUCION_TICKET actualizarSolucion)
        {
            try
            {
                solucionRepositorio.Modificar(actualizarSolucion);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede actualizar el registro ", ex);
            }
        }

        public void eliminarSolucion(int Solucion_TicketID)
        {
            try
            {
                solucionRepositorio.Eliminar(Solucion_TicketID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede eliminar el registro ", ex);
            }
        }

        public IEnumerable<SOLUCION_TICKET> ListarTodo()
        {
            try
            {
                return solucionRepositorio.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede insertar Registrar ", ex);
            }
        }

        public SOLUCION_TICKET buscarPorID(int id)
        {
            try
            {
                return solucionRepositorio.buscarPorID(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo insertar el registro", ex);
            }
        }
        public SOLUCION_TICKET buscarPorEstado(int estado)
        {
            try
            {
                return solucionRepositorio.buscarPorEstado(estado);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo insertar el registro", ex);
            }
        }

        public SOLUCION_TICKET buscarPorTipoCategoria(string tipo)
        {
            try
            {
                return solucionRepositorio.buscarPorTipoCategoria(tipo);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo insertar el registro", ex);
            }
        }

    }
}
