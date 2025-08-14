using CT.Dominio.Modelo.Abstracciones;
using CT.Dominio.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.Infraestructura.AccesoDatos.Repositorio.Implementaciones
{
    public class PrioridadRepositorioImpl : BaseRepositorioImpl<PRIORIDAD> , IPrioridadRepositorio
    {
        public PRIORIDAD buscarPorID(int id)
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    var resultado = from pasc in context.PRIORIDAD
                                    where pasc.PrioridadID == id
                                    select pasc;
                    return resultado.Single();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo encontrar el registro", ex);
            }

        }

        public PRIORIDAD buscarPorTipo(string Tipo)
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    var resultado = from pasc in context.PRIORIDAD
                                    where pasc.Tipo == Tipo
                                    select pasc;
                    return resultado.Single();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo encontrar el registro", ex);
            }

        }

        public PRIORIDAD buscarPorDescripcion(string Descripcion)
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    var resultado = from pasc in context.PRIORIDAD
                                    where pasc.DescripcionPrioridad.Contains(Descripcion)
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
