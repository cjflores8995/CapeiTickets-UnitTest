using CT.Dominio.Modelo.Entidades;
using CT.Dominio.Modelo.Abstracciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.Infraestructura.AccesoDatos.Repositorio.Implementaciones
{
    public class TicketRepositorioImpl : BaseRepositorioImpl<TICKET> , ITicketRepositorio
    {
        public TICKET buscarPorID(int id)
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    var resultado = from pasc in context.TICKET
                                    where pasc.TicketID == id
                                    select pasc;
                    return resultado.Single();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo encontrar el registro", ex);
            }

        }

        public TICKET buscarPorFechaCreacion(DateTime FecCreacion)
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    var resultado = from pasc in context.TICKET
                                    where pasc.FechaCreacion == FecCreacion
                                    select pasc;
                    return resultado.Single();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo encontrar el registro", ex);
            }

        }
    }
}
