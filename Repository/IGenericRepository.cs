using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProgramacion22.Repository
{
    public interface IGenericRepository<T> where T : class
    {
        void Agregar(T entity);
        List<T> ObtenerTodos();
        List<T> ObtenerTodosCon(string propiedadRelacionada);
        T ObtenerPorId(int id);
        void Modificar(T entity);
        void Eliminar(T entity);
    }
}
