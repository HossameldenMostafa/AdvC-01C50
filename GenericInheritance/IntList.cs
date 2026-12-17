using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.GenericInheritance
{
    internal class IntList : MyList<int>
    {
        public int Sum()
        {
            int sum = 0;
            foreach(int item in items)
                sum += item;

            return sum;
        }
    }
}
