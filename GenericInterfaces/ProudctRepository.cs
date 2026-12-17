using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.GenericInterfaces
{
    internal class ProudctRepository : IRepository<Product>
    {
        private readonly List<Product> products = new();
        public void Add(Product item)
        {
            products.Add(item);
        }

        public void Delete(Product item)
        {
            products.Remove(item);
        }

        public IEnumerable<Product> GetAll()
        {
            return products;
        }

        public void Update(Product item)
        {
            Console.WriteLine("Product Updated");
        }
    }
}
