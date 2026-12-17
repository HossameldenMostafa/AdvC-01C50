using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.GenericMethods
{
    internal static class Utility
    {
        public static void Swap<T>(ref T a , ref T b)
        {
            T Temp = a;
            a = b;
            b = Temp;
        }
        public static void PrintArray<T>(T[] array)
        {
            foreach (var item in array)
                Console.WriteLine(item);
        }
        public static T FindMax<T>(T[] items) where T : IComparable<T>
        {
            T max = items[0];
            foreach (T item in items)
            {
                if (item.CompareTo(max) > 0)
                    max = item;
            }
            return max;
        }
    }
}
