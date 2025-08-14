using CT.Dominio.Modelo.Abstracciones;
using CT.Dominio.Modelo.Entidades;
using CT.Infraestructura.AccesoDatos.Repositorio.Implementaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.App.Aplicacion.ClaseServicio
{
    public class UsuarioServicio
    {
        readonly IUsuarioRepositorio usuarioRepositorio;
        public UsuarioServicio()
        {
            usuarioRepositorio = new UsuarioRepositorioImpl();
        }
        public void insertarUsuario(USUARIO nuevoUsuario)
        {
            try
            {
                usuarioRepositorio.Agregar(nuevoUsuario);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede insertar Registrar ", ex);
            }
        }

        public void modificarUsuario(USUARIO actualizarUsuario)
        {
            try
            {
                usuarioRepositorio.Modificar(actualizarUsuario);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede actualizar el registro ", ex);
            }
        }

        public void eliminarUsuario(int UsuarioID)
        {
            try
            {
                usuarioRepositorio.Eliminar(UsuarioID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede eliminar el registro ", ex);
            }
        }

        public IEnumerable<USUARIO> ListarTodo()
        {
            try
            {
                return usuarioRepositorio.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Servicio: No se puede listar ", ex);
            }
        }

        public USUARIO buscarPorCorreo(string Correo)
        {
            try
            {
                return usuarioRepositorio.buscarPorCorreo(Correo);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo encontrar el registro", ex);
            }
        }

        public USUARIO buscarPorTelefono(string Telefono)
        {
            try
            {
                return usuarioRepositorio.buscarPorTelefono(Telefono);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo encontrar el registro", ex);
            }
        }

        public USUARIO buscarPorNick(string NickUsuario)
        {
            try
            {
                return usuarioRepositorio.buscarPorNick(NickUsuario);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: No se pudo encontrar el registro", ex);
            }
        }

    }
}
