using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.GenericConstraints
{
    internal class Container<T> where T : class , IComparable , new() 
    {
        public T Value { get; set; }
        public Container(T value)
        {
            Value = value;
        }
    }
}
