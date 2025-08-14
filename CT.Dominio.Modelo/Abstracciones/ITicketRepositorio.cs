using CT.Dominio.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;

namespace CT.Dominio.Modelo.Abstracciones
{
    public interface ITicketRepositorio : IBaseRepositorio<TICKET> 
    {
        TICKET buscarPorID(int id);
        TICKET buscarPorFechaCreacion(DateTime FecCreacion);
    }
}
