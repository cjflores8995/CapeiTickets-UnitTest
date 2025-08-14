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
    public class RolServicio
    {
        readonly IRolRepositorio rolRepositorio;
        public RolServicio()
        {
            rolRepositorio = new RolRepositorioImpl();
        }
        public void insertarRol(ROL nuevaRol)
        {
            try
            {
                rolRepositorio.Agregar(nuevaRol);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede insertar Registrar ", ex);
            }
        }

        public void modificarRol(ROL actualizarRol)
        {
            try
            {
                rolRepositorio.Modificar(actualizarRol);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede actualizar el registro ", ex);
            }
        }

        public void eliminarRol(int RolID)
        {
            try
            {
                rolRepositorio.Eliminar(RolID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede eliminar el registro ", ex);
            }
        }

        public IEnumerable<ROL> ListarTodo()
        {
            try
            {
                return rolRepositorio.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede insertar Registrar ", ex);
            }
        }

        public List<ROL> ObtenerRol()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CapeiTicketsEntities"].ConnectionString;
            List<ROL> roles = new List<ROL>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT RolID, NombreRol FROM Rol";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    ROL rol = new ROL
                    {
                        RolID = (int)reader["RolID"],
                        NombreRol = reader["NombreRol"].ToString()
                    };
                    roles.Add(rol);
                }
            }

            return roles;
        }

    }
}
