using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.Dominio.Modelo.Abstracciones
{
    public interface IBaseRepositorio<TEntity> where TEntity : class
    {
        void Agregar(TEntity entity);
        void Eliminar(int id);
        void Modificar(TEntity entity);
        IEnumerable<TEntity> GetAll();
        TEntity GetById(int id);

    }
}
