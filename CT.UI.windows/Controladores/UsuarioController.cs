using CT.App.Aplicacion.ClaseServicio;
using CT.Dominio.Modelo.Entidades;
using CT.UI.windows.VistaModelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CT.UI.windows.Controladores
{
    public class UsuarioController
    {
        private UsuarioServicio servicio;

        public UsuarioController()
        {
            servicio = new UsuarioServicio();
        }
        public bool ActualizarUsuario(UsuarioVistaModelo nuevoUsuarioVistaModelo)
        {
            try
            {
                USUARIO nuevoUsuario = new USUARIO
                {
                    UsuarioID = nuevoUsuarioVistaModelo.usuarioID,
                    Nombres = nuevoUsuarioVistaModelo.nombres,
                    Apellidos = nuevoUsuarioVistaModelo.apellidos,
                    Correo = nuevoUsuarioVistaModelo.correo,
                    Telefono = nuevoUsuarioVistaModelo.telefono,
                    NickUsuario = nuevoUsuarioVistaModelo.nickUsuario,
                    ContraseñaHash = nuevoUsuarioVistaModelo.contraseñaHash,
                    Codigo = nuevoUsuarioVistaModelo.codigo,
                    FechaCreacion = nuevoUsuarioVistaModelo.fechaCreacion,
                    EstadoUsuario = nuevoUsuarioVistaModelo.estadoUsuario,
                    RolID = nuevoUsuarioVistaModelo.rolID
                };
                servicio.modificarUsuario(nuevoUsuario);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public bool InsertarUsuario(UsuarioVistaModelo nuevoUsuarioVistaModelo)
        {
            try
            {
                USUARIO nuevoUsuario = new USUARIO
                {
                    Nombres = nuevoUsuarioVistaModelo.nombres,
                    Apellidos = nuevoUsuarioVistaModelo.apellidos,
                    Correo = nuevoUsuarioVistaModelo.correo,
                    Telefono = nuevoUsuarioVistaModelo.telefono,
                    NickUsuario = nuevoUsuarioVistaModelo.nickUsuario,
                    ContraseñaHash = nuevoUsuarioVistaModelo.contraseñaHash,
                    Codigo = nuevoUsuarioVistaModelo.codigo,
                    FechaCreacion = nuevoUsuarioVistaModelo.fechaCreacion,
                    EstadoUsuario = nuevoUsuarioVistaModelo.estadoUsuario,
                    RolID = nuevoUsuarioVistaModelo.rolID
                };
                servicio.insertarUsuario(nuevoUsuario);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public IEnumerable<UsuarioVistaModelo> ListarTodo()
        {
            var usuario = servicio.ListarTodo();
            return usuario.Select(e => new UsuarioVistaModelo
            {
                usuarioID = e.UsuarioID,
                rolID = e.RolID,
                nombres = e.Nombres,
                apellidos = e.Apellidos,
                correo = e.Correo,
                telefono = e.Telefono,
                nickUsuario = e.NickUsuario,
                contraseñaHash = e.ContraseñaHash,
                codigo = e.Codigo,
                fechaCreacion = e.FechaCreacion,
                estadoUsuario = e.EstadoUsuario,
            }).ToList();
        }

        public bool EliminarUsuario(int id)
        {
            try
            {
                servicio.eliminarUsuario(id);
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
