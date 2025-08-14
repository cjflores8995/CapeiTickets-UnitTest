using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.UI.windows.VistaModelos
{
    public class UsuarioVistaModelo
    {
        public int usuarioID { get; set; }
        public string nombres { get; set; }
        public string apellidos { get; set; }
        public string correo { get; set; }
        public string telefono { get; set; }
        public string nickUsuario { get; set; }
        public System.DateTime fechaCreacion { get; set; }
        public int rolID { get; set; }
        public int estadoUsuario { get; set; }
        public byte[] contraseñaHash { get; set; }
        public string codigo { get; set; }
    }
}
