using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem
{
    public class Product
    {
        public delegate bool ProductFilter(Product product);
        public string Name;
        public double Price;
        public string Category;


        public static List<Product> FilterProducts(List<Product> products, ProductFilter filter) { 
        List<Product> filteredProducts = new List<Product>();
            foreach (Product product in products) {
                if (filter(product)) {
                    filteredProducts.Add(product);
                }
            }
        return filteredProducts;
        }
        public override string ToString()
        {
          return $"{Name}- {Price} AZN - {Category}";
        }
    }
}
