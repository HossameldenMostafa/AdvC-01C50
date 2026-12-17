using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DefaultKeyword
{
    internal class SafeList<T>
    {
        private List<T> items = new();

        public void Add(T item)
            => items.Add(item);

        public T GetAt(int index)
        {
            if (index >= 0 && index < items.Count)
                return items[index];
            else
                return default(T);
        }
    }
}
