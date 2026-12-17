using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.GenericInterfaces
{
    internal interface IRepository<T>
    {
        void Add(T item);
        IEnumerable<T> GetAll();
        void Delete(T item);
        void Update(T item);
    }
}
