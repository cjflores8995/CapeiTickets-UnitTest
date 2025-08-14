using CT.Dominio.Modelo.Abstracciones;
using CT.Dominio.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.Infraestructura.AccesoDatos.Repositorio.Implementaciones
{
    public class UsuarioRepositorioImpl : BaseRepositorioImpl<USUARIO>, IUsuarioRepositorio
    {
        public USUARIO buscarPorCorreo(string Correo)
        {
                try
                {
                    using (var context = new CapeiTicketsEntities())
                    {
                        var resultado = from pasc in context.USUARIO
                                        where pasc.Correo == Correo
                                        select pasc;
                        return resultado.Single();
                    }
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
                using (var context = new CapeiTicketsEntities())
                {
                    var resultado = from pasc in context.USUARIO
                                    where pasc.Telefono == Telefono
                                    select pasc;
                    return resultado.Single();
                }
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
                using (var context = new CapeiTicketsEntities())
                {
                    var resultado = from pasc in context.USUARIO
                                    where pasc.NickUsuario == NickUsuario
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
