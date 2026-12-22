using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using task_2_advanced_C_;
namespace task_2_advanced_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Catalog
            List<Product> catalog = new()
           {
             new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
             new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
             new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
             new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
             new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
             new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
             new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
             new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
             new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
             new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
           };

            #endregion

            #region Task01
            Console.WriteLine("-----------Electronics----------");
            List<Product> electronics = ProductMethod.SearchProduct(catalog, (p) => p.Category == "Electronics");//Func delegate with lambda
            PrintProduct(electronics);
            Console.WriteLine("-----------Under50$----------");
            List<Product> cheaper = ProductMethod.SearchProduct(catalog, (p) => p.Price < 50);//Func delegate with lambda
            PrintProduct(cheaper);
            Console.WriteLine("-----------In Stock----------");
            List<Product> inStock = ProductMethod.SearchProduct(catalog, (p) => p.Stock > 0);//Func delegate with lambda
            PrintProduct(inStock);
            Console.WriteLine("-----------Clothing under 100----------");
            List<Product> clothingUnder100 = ProductMethod.SearchProduct(catalog, (p) => p.Category == "Clothing" && p.Price < 100);//Func delegate with lambda
            PrintProduct(clothingUnder100);

            #endregion

            #region Print Reports
            Console.WriteLine("----------- Short Report ----------");
            ProductMethod.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
            Console.WriteLine("----------- Detailed Report ----------");
            ProductMethod.PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
            #endregion

            #region Scenario 3
            Console.WriteLine("----------- Summary List ----------");
            List<string> summary = ProductMethod.TransformProducts(catalog, p => $"{p.Name}({p.Price})");
            foreach (string s in summary) { Console.WriteLine(s); }
            #endregion

            #region Scenario 4
            Console.WriteLine("----------- Price Label ----------");
            List<string> lables = ProductMethod.TransformProducts(catalog, (p) => p.Price > 100 ? "Expensive!" : "Affordable");
            for (int i = 0; i < lables.Count; i++)
            {
                Console.WriteLine($"{catalog[i].Name}:{lables[i]}");
            }
            #endregion

            #region Scenario 5
            Console.WriteLine("----------- Low-Stock Alert----------");
            List<Product> products = ProductMethod.FilterProducts(catalog, p => p.Stock < 20);
            for (int i = 0; i < products.Count; i++)
            {
                Console.WriteLine($"[LOW STOCK] {products[i].Name}:only {products[i].Stock} left!");
            }
            #endregion
        }
        public static void PrintProduct(List<Product> products)
        {
            foreach (var p in products)

            {
                Console.WriteLine($" {p.Name} -  ${p.Price} - Stock: {p.Stock}");

            }

        }
    }
}
