using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.GenericInheritance
{
    internal class MyList<T>
    {
        protected List<T> items = new(); // Empty List Called items
        public void Add(T item)
            => items.Add(item);
        public int Count => items.Count;
    }
}
