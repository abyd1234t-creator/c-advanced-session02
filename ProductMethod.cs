using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using task_2_advanced_C_;

namespace task_2_advanced_C_
{
    public static class ProductMethod
    {
        public static List<Product> SearchProduct(List<Product> products, Func<Product, bool> condation)
        {
            List<Product> result = new List<Product>();
            foreach (Product p in products)
            {
                if (condation(p))
                {
                    result.Add(p);
                }
            }
            return result;
        }
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product p in products)
            {
                action(p);
            }
        }
        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
        {
            List<string> result = new List<string>();
            foreach (Product p in products) { result.Add(transform(p)); }
            return result;
        }
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> predicate)
        {
         List<Product> result=new List<Product>();
            foreach (Product p in products)
            {
                if(predicate(p))
                    result.Add(p);
            }
            return result;
        }
    }
}
