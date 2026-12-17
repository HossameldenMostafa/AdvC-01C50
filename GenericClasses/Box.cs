using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.GenericClasses
{
    internal class Box<T> // Type , Template
    {
        public T Value { get; set; }
        public Box(T value)
        {
            Value = value;
        }
    }
}
