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
    public class PrioridadServicio
    {
        readonly IPrioridadRepositorio prioridadRepositorio;
        public PrioridadServicio()
        {
            prioridadRepositorio = new PrioridadRepositorioImpl();
        }
        public void insertarPrioridad(PRIORIDAD nuevaPrioridad)
        {
            try
            {
                prioridadRepositorio.Agregar(nuevaPrioridad);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede insertar Registrar ", ex);
            }
        }

        public void modificarPrioridad(PRIORIDAD actualizarPrioridad)
        {
            try
            {
                prioridadRepositorio.Modificar(actualizarPrioridad);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede actualizar el registro ", ex);
            }
        }

        public void eliminarPrioridad(int PrioridadID)
        {
            try
            {
                prioridadRepositorio.Eliminar(PrioridadID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede eliminar el registro ", ex);
            }
        }

        public IEnumerable<PRIORIDAD> ListarTodo()
        {
            try
            {
                return prioridadRepositorio.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede insertar Registrar ", ex);
            }
        }

        public PRIORIDAD buscarPorID(int id)
        {
            try
            {
                return prioridadRepositorio.buscarPorID(id);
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
                return prioridadRepositorio.buscarPorTipo(Tipo);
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
                return prioridadRepositorio.buscarPorDescripcion(Descripcion);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo encontrar el registro", ex);
            }
        }

        public List<string> ObtenerPrioridadesPorEstado()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CapeiTicketsEntities"].ConnectionString;
            List<string> prioridades = new List<string>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT Tipo FROM Prioridad WHERE EstadoPrioridad = 1"; // Filtramos por estado activo
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string tipo = reader["Tipo"].ToString();
                    prioridades.Add(tipo);
                }
            }

            return prioridades;
        }

    }
}
