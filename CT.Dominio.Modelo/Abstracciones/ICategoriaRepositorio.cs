using CT.Dominio.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.Dominio.Modelo.Abstracciones
{
    public interface ICategoriaRepositorio : IBaseRepositorio<CATEGORIA>
    {
        CATEGORIA buscarPorTipo(string tipo);
        CATEGORIA buscarPorEstado(int estado);
        CATEGORIA buscarPorPalabra(string palabra);
    }
}
