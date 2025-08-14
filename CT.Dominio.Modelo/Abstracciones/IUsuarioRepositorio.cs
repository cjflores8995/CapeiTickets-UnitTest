using CT.Dominio.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.Dominio.Modelo.Abstracciones
{
    public interface IUsuarioRepositorio : IBaseRepositorio<USUARIO>
    {
        USUARIO buscarPorCorreo(string Correo);
        USUARIO buscarPorTelefono(string Telefono);
        USUARIO buscarPorNick(string NickUsuario);
    }
}
