using CT.Dominio.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.Dominio.Modelo.Abstracciones
{
    public interface IPrioridadRepositorio : IBaseRepositorio<PRIORIDAD>
    {
        PRIORIDAD buscarPorID(int id);
        PRIORIDAD buscarPorTipo(string Tipo);
        PRIORIDAD buscarPorDescripcion(string Descripcion);
    }
}
