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
    public class CategoriaController
    {
        private CategoriaServicio servicio;

        public CategoriaController()
        {
            servicio = new CategoriaServicio();
        }
        public bool ActualizarCategoria(CategoriaVistaModelo nuevaCategoriaVistaModelo)
        {
            CATEGORIA nuevaCategoria = new CATEGORIA();
            try
            {
                nuevaCategoria.Nombre = nuevaCategoriaVistaModelo.nombre;
                nuevaCategoria.DescripcionCategoria = nuevaCategoriaVistaModelo.descripcionCategoria;
                nuevaCategoria.EstadoCategoria = nuevaCategoriaVistaModelo.estadoCategoria;
                nuevaCategoria.CategoriaID = nuevaCategoriaVistaModelo.categoriaID;
                servicio.modificarCategoria(nuevaCategoria);
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public bool InsertarCategoria(CategoriaVistaModelo nuevaCategoriaVistaModelo)
        {
            CATEGORIA nuevaCategoria = new CATEGORIA();
            try
            {
                nuevaCategoria.Nombre = nuevaCategoriaVistaModelo.nombre;
                nuevaCategoria.DescripcionCategoria = nuevaCategoriaVistaModelo.descripcionCategoria;
                nuevaCategoria.EstadoCategoria = nuevaCategoriaVistaModelo.estadoCategoria;
                nuevaCategoria.CategoriaID = nuevaCategoriaVistaModelo.categoriaID;
                servicio.insertarCategoria(nuevaCategoria);
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public IEnumerable<CategoriaVistaModelo> ListarTodo()
        {
            var categoria = servicio.ListarTodo();
            return categoria.Select(e => new CategoriaVistaModelo
            {
                categoriaID = e.CategoriaID,
                nombre = e.Nombre,
                descripcionCategoria = e.DescripcionCategoria,
                estadoCategoria = e.EstadoCategoria,
            }).ToList();
        }

        public bool EliminarCategoria(int id)
        {
            try
            {
                servicio.eliminarCategoria(id);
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
