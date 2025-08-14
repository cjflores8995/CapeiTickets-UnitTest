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
    public class PrioridadController
    {
        private PrioridadServicio servicio;

        public PrioridadController()
        {
            servicio = new PrioridadServicio();
        }
        public bool ActualizarPrioridad(PrioridadVistaModelo nuevaPrioridadVistaModelo)
        {
            PRIORIDAD nuevaPrioridad = new PRIORIDAD();
            try
            {
                nuevaPrioridad.Tipo = nuevaPrioridadVistaModelo.tipo;
                nuevaPrioridad.DescripcionPrioridad = nuevaPrioridadVistaModelo.descripcionPrioridad;
                nuevaPrioridad.EstadoPrioridad = nuevaPrioridadVistaModelo.estadoPrioridad;
                nuevaPrioridad.PrioridadID = nuevaPrioridadVistaModelo.prioridadID;
                servicio.modificarPrioridad(nuevaPrioridad);
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public bool InsertarPrioridad(PrioridadVistaModelo nuevaPrioridadVistaModelo)
        {
            PRIORIDAD nuevaPrioridad = new PRIORIDAD();
            try
            {
                nuevaPrioridad.Tipo = nuevaPrioridadVistaModelo.tipo;
                nuevaPrioridad.DescripcionPrioridad = nuevaPrioridadVistaModelo.descripcionPrioridad;
                nuevaPrioridad.EstadoPrioridad = nuevaPrioridadVistaModelo.estadoPrioridad;
                nuevaPrioridad.PrioridadID = nuevaPrioridadVistaModelo.prioridadID;
                servicio.insertarPrioridad(nuevaPrioridad);
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public IEnumerable<PrioridadVistaModelo> ListarTodo()
        {
            var prioridad = servicio.ListarTodo();
            return prioridad.Select(e => new PrioridadVistaModelo
            {
                prioridadID = e.PrioridadID,
                tipo = e.Tipo,
                descripcionPrioridad = e.DescripcionPrioridad,
                estadoPrioridad = e.EstadoPrioridad,
            }).ToList();
        }

        public bool EliminarPrioridad(int id)
        {
            try
            {
                servicio.eliminarPrioridad(id);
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
