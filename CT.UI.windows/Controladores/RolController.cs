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
    public class RolController
    {
        private RolServicio servicio;

        public RolController()
        {
            servicio = new RolServicio();
        }
        public bool ActualizarRol(RolVistaModelo nuevoRolVistaModelo)
        {
            ROL nuevoRol = new ROL();
            try
            {
                nuevoRol.NombreRol = nuevoRolVistaModelo.nombreRol;
                nuevoRol.RolID = nuevoRolVistaModelo.rolID;
                servicio.modificarRol(nuevoRol);
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public bool InsertarRol(RolVistaModelo nuevoRolVistaModelo)
        {
            ROL nuevoRol = new ROL();
            try
            {
                nuevoRol.NombreRol = nuevoRolVistaModelo.nombreRol;
                nuevoRol.RolID = nuevoRolVistaModelo.rolID;
                servicio.insertarRol(nuevoRol);
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public IEnumerable<RolVistaModelo> ListarTodo()
        {
            var rol = servicio.ListarTodo();
            return rol.Select(e => new RolVistaModelo
            {
                rolID = e.RolID,
                nombreRol = e.NombreRol,
            }).ToList();
        }

        public bool EliminarRol(int id)
        {
            try
            {
                servicio.eliminarRol(id);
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
