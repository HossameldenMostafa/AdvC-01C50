using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.GenericClasses
{
    internal class MyStack<T>
    {
        private T[] _items;
        private int _top;

        public int Count => _top;

        public MyStack(int capacity)
        {
            _items = new T[capacity];
            _top = 0;
        }

        public void Push(T item)
        {
            _items[_top++] = item;
        }

        public T? Pop()
        {
            return _items[--_top];
        }
    }
}
