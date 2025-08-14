using CT.Dominio.Modelo.Abstracciones;
using CT.Dominio.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.Infraestructura.AccesoDatos.Repositorio.Implementaciones
{
    public class Solucion_TicketRepositorioImpl : BaseRepositorioImpl<SOLUCION_TICKET> , ISolucion_TicketRepositorio
    {
        public SOLUCION_TICKET buscarPorID(int id)
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    var resultado = from sol in context.SOLUCION_TICKET
                                    where sol.SolucionTicketID == id
                                    select sol;
                    return resultado.Single();
                }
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
                using (var context = new CapeiTicketsEntities())
                {
                    var resultado = from sol in context.SOLUCION_TICKET
                                    where sol.EstadoSolucion == estado
                                    select sol;
                    return resultado.FirstOrDefault();
                }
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
                using (var context = new CapeiTicketsEntities())
                {
                    var resultado = from sol in context.SOLUCION_TICKET
                                    where sol.TICKET.CATEGORIA.Nombre == tipo
                                    select sol;
                    return resultado.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo insertar el registro", ex);
            }
        }

    }
}
