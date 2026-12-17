using Demo.DefaultKeyword;
using Demo.GenericClasses;
using Demo.GenericConstraints;
using Demo.GenericInheritance;
using Demo.GenericInterfaces;
using Demo.GenericMethods;
using Demo.MultipleParameters;
using Demo.StaticWithGeneric;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Generics Overview

            //List<int> Numbers = new List<int>() { 1, 2, 3 };
            //List<string> Names = new List<string>();
            //List<char> Namess = new List<char>();

            #endregion

            #region Generic Classes

            #region Example 01
            //Box<int> B1 = new Box<int>(1);
            //Box<string> B2 = new Box<string>("Ahmed");
            //Box<double> B3 = new Box<double>(10.20); 
            #endregion

            #region Example 02

            //MyStack<int> stack = new(3);

            //stack.Push(1);
            //stack.Push(2);
            //stack.Push(3);

            //Console.WriteLine(stack.Pop());
            //Console.WriteLine(stack.Pop());
            //Console.WriteLine(stack.Pop());

            //Console.WriteLine(stack.Count);
            ////for (int i = 0; i < stack.Count; i++)
            ////    Console.WriteLine(stack[i]);

            //MyStack<string> stack2 = new(3);

            //stack2.Push("Ali");
            //stack2.Push("Alia");
            //stack2.Push("Aliaa");


            #endregion

            #endregion

            #region Multiple Type Class Parameters

            //Pair<int , int> P1 = new Pair<int , int>(1, 2);
            //Pair<int , string> P2 = new Pair<int , string>(1, "Ali");
            //Pair<double, char , int> P3 = new(10.20, 'C' , 2);
            //Pair<int, string, double> Emp = new(1, "Hossam", 4000.00);

            #endregion

            #region Generic Methods

            #region Example 01

            //int a = 5;
            //int b = 6;
            //Console.WriteLine($"Before Swap A = {a}");
            //Console.WriteLine($"Before Swap B = {b}");
            //Console.WriteLine();
            //Utility.Swap(ref a, ref b);
            //Console.WriteLine($"After Swap A = {a}");
            //Console.WriteLine($"After Swap B = {b}");

            #endregion

            #region Example 02

            //int[] Numbers = { 5, 2, 3, 4, 1, 9, 3 };
            //// Print Array
            //Utility.PrintArray<int>(Numbers);
            //// Find Max Number in Array
            //Utility.FindMax(Numbers);

            #endregion

            #endregion

            #region Generic Interface

            // Add    Product , Basket , Brand , Type , User
            // Update Product , Basket , Brand , Type , User
            // Delete Product , Basket , Brand , Type , User
            // GetAll Product , Basket , Brand , Type , User

            //IRepository<Product> productRepo = new ProudctRepository();

            //productRepo.Add(new Product(1, "IPhone 18 Pro Max", 120000.00M));
            //productRepo.Add(new Product(2, "IPhone 17 Pro Max", 90000.00M));

            //IEnumerable<Product> allProducts = productRepo.GetAll();
            //Console.WriteLine(allProducts.Count());

            #endregion

            #region Generic Constraints

            #region where T : class

            //Container<string> y = new("Ahmed");

            #endregion

            #region where T : struct

            //Container<int> x = new(5);

            #endregion

            #endregion

            #region Static With Generics

            // Count = 0

            //Counter<int>.Increment(); // 1
            //Counter<int>.Increment(); // 2
            //Counter<int>.Increment(); // 3
            //Counter<int>.Increment(); // 4

            //Counter<string>.Increment(); // 5
            //Counter<string>.Increment(); // 6
            //Counter<string>.Increment(); // 7
            //Counter<string>.Increment(); // 8

            //Counter<double>.Increment();
            //Counter<double>.Increment();
            //Counter<double>.Increment();
            //Counter<double>.Increment();

            //Counter<int>.Increment();

            //Console.WriteLine(Counter<int>.Count);
            //Console.WriteLine(Counter<string>.Count);
            //Console.WriteLine(Counter<double>.Count);

            #endregion

            #region Generic Inheritance

            //IntList L1 = new IntList();
            //DoubleList D1 = new DoubleList();

            #endregion

            #region Default Keyword

            //SafeList<int> SL = new();

            //SL.Add(10);
            //SL.Add(20);

            //Console.WriteLine(SL.GetAt(10));

            #endregion

            #region Covariance & Contravariance

            // IN 
            // OUT

            #endregion
        }
    }
}
