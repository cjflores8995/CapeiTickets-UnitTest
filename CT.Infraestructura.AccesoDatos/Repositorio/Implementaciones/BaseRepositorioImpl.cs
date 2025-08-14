using CT.Dominio.Modelo.Abstracciones;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CT.Infraestructura.AccesoDatos.Repositorio.Implementaciones
{
    public class BaseRepositorioImpl<TEntity> : IDisposable, IBaseRepositorio<TEntity> where TEntity : class
    {
        public void Agregar(TEntity entity)
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    context.Set<TEntity>().Add(entity);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {

                throw new Exception("No se puede guardar el registro", ex);
            }

        }
        public void Modificar(TEntity entity)
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    context.Entry(entity).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("No se puede actualizar el registro", ex);
            }
        }
        public void Eliminar(int id)
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    var entity = context.Set<TEntity>().Find(id);
                    context.Set<TEntity>().Remove(entity);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {

                throw new Exception("No se puede eliminar el registro", ex);
            }

        }
        public IEnumerable<TEntity> GetAll()
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    return context.Set<TEntity>().ToList();
                }
            }
            catch (Exception ex)
            {

                throw new Exception("No se puedieron recuperar los registros", ex);
            }
        }
        public TEntity GetById(int id)
        {
            try
            {
                using (var context = new CapeiTicketsEntities())
                {
                    return context.Set<TEntity>().Find(id);
                }
            }
            catch (Exception ex)
            {

                throw new Exception("No se puede recuperar el registro", ex);
            }
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}