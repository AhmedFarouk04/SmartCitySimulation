using System.Collections.Generic;
using System.Linq;
using SmartCity.Core.Interfaces;

namespace SmartCity.Data.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        private readonly List<T> _items;

        public GenericRepository()
        {
            _items = new List<T>();
        }

        public void Add(T item)
        {
            if (item == null) return;
            _items.Add(item);
        }

        public void Remove(T item)
        {
            if (item == null) return;
            _items.Remove(item);
        }

        public IEnumerable<T> GetAll()
        {
            return _items.AsReadOnly();
        }

        public T GetById(int id)
        {
            var prop = typeof(T).GetProperty("Id");
            if (prop == null) return default!;
            return _items.FirstOrDefault(i => (int)(prop.GetValue(i) ?? 0) == id)!;
        }
    }
}
