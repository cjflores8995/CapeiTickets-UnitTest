using CT.Dominio.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.Dominio.Modelo.Abstracciones
{
    public interface ISolucion_TicketRepositorio : IBaseRepositorio<SOLUCION_TICKET>
    {
        SOLUCION_TICKET buscarPorID(int id);
        SOLUCION_TICKET buscarPorEstado(int estado);
        SOLUCION_TICKET buscarPorTipoCategoria(string tipo);
    }
}
