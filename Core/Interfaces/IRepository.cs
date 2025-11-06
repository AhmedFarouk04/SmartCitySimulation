using System.Collections.Generic;

namespace SmartCity.Core.Interfaces
{
    public interface IRepository<T>
    {
        void Add(T item);
        void Remove(T item);
        IEnumerable<T> GetAll();
        T GetById(int id);
    }
}
