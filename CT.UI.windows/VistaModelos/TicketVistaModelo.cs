using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.UI.windows.VistaModelos
{
    public class TicketVistaModelo
    {
        public int ticketID { get; set; }
        public int categoriaID { get; set; }
        public int usuarioID { get; set; }
        public int prioridadID { get; set; }
        public System.DateTime fechaCreacion { get; set; }
        public string tema { get; set; }
        public string descripcionTicket { get; set; }
        public int estadoTicket { get; set; }
        public string solucionTicket { get; set; }

    }
}
