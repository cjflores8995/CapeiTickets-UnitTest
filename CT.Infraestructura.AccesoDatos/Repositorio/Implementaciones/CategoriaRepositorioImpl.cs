using CT.Dominio.Modelo.Abstracciones;
using CT.Dominio.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.Infraestructura.AccesoDatos.Repositorio.Implementaciones
{
    public class CategoriaRepositorioImpl : BaseRepositorioImpl<CATEGORIA> , ICategoriaRepositorio
    {
        public CATEGORIA buscarPorTipo(string tipo)
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    var resultado = from cat in context.CATEGORIA
                                    where cat.Nombre == tipo
                                    select cat;
                    return resultado.Single();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo insertar el registro", ex);
            }
        }

        public CATEGORIA buscarPorEstado(int estado)
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    var resultado = from cat in context.CATEGORIA
                                    where cat.EstadoCategoria == estado
                                    select cat;
                    return resultado.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo insertar el registro", ex);
            }
        }

        public CATEGORIA buscarPorPalabra(string palabra)
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    var resultado = from cat in context.CATEGORIA
                                    where cat.DescripcionCategoria.Contains(palabra)
                                    select cat;
                    return resultado.Single();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo insertar el registro", ex);
            }
        }
    }
}
