using CT.Dominio.Modelo.Abstracciones;
using CT.Dominio.Modelo.Entidades;
using CT.Infraestructura.AccesoDatos.Repositorio.Implementaciones;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.App.Aplicacion.ClaseServicio
{
    public class CategoriaServicio
    {
        readonly ICategoriaRepositorio categoriaRepositorio;
        public CategoriaServicio()
        {
            categoriaRepositorio = new CategoriaRepositorioImpl();
        }
        public void insertarCategoria(CATEGORIA nuevaCategoria)
        {
            try
            {
                categoriaRepositorio.Agregar(nuevaCategoria);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede insertar Registrar ", ex);
            }
        }

        public void modificarCategoria(CATEGORIA actualizarCategoria)
        {
            try
            {
                categoriaRepositorio.Modificar(actualizarCategoria);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede actualizar el registro ", ex);
            }
        }

        public void eliminarCategoria(int CategoriaID)
        {
            try
            {
                categoriaRepositorio.Eliminar(CategoriaID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede eliminar el registro ", ex);
            }
        }

        public IEnumerable<CATEGORIA> ListarTodo()
        {
            try
            {
                return categoriaRepositorio.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede insertar Registrar ", ex);
            }
        }

        public CATEGORIA buscarPorTipo(string tipo)
        {
            try
            {
                return categoriaRepositorio.buscarPorTipo(tipo);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo encontrar el registro", ex);
            }
        }
        public CATEGORIA buscarPorEstado(int estado)
        {
            try
            {
                return categoriaRepositorio.buscarPorEstado(estado);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo encontrar el registro", ex);
            }
        }

        public CATEGORIA buscarPorPalabra(string palabra)
        {
            try
            {
                return categoriaRepositorio.buscarPorPalabra(palabra);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo encontrar el registro", ex);
            }
        }

        public List<CATEGORIA> ObtenerCategorias()
        {
            List<CATEGORIA> categorias = new List<CATEGORIA>();

            string connectionString = ConfigurationManager.ConnectionStrings["CapeiTicketsEntities"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT CategoriaID, Nombre FROM Categoria WHERE EstadoCategoria = 1";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    CATEGORIA categoria = new CATEGORIA
                    {
                        CategoriaID = (int)reader["CategoriaID"],
                        Nombre = reader["Nombre"].ToString()
                    };
                    categorias.Add(categoria);
                }
            }

            return categorias;
        }
    }
}
