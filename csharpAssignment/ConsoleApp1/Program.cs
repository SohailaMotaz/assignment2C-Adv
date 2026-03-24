//C# Assignment 2
using System;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace HelloWorld
{
    class Program
    {

        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; } // "Electronics", "Clothing", "Food", "Books" 
            public double Price { get; set; }
            public int Stock { get; set; }
            public override string ToString()
            {
                return ($"{Name} - ${Price} (Stock: {Stock})");
            }
        }

        public static List<Product> catalog = new(){
            new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
            new Product { Id=2,Name="Phone", Category="Electronics", Price=800, Stock=25 },
            new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
            new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
            new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
            new Product {Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
            new Product {Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
            new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
            new Product { Id=9,Name="Headphones", Category="Electronics", Price=150, Stock=40 },
            new Product {Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
        };

        // i used predicate becuase it is the same as Func<Product,bool>
        public static List<Product> SearchProducts(List<Product> ProductList, Predicate<Product> IsMatch)
        {
            List<Product> MatchedProducts = new List<Product>();
            foreach (Product product in ProductList)
            {
                if (IsMatch(product)) MatchedProducts.Add(product);
            }
            return MatchedProducts;
        }

        public static void PrintProductList(List<Product> products, string title)
        {
            Console.WriteLine($"--- {title} ---");
            foreach (Product product in products)
            {
                Console.WriteLine(product.ToString());
            }
            Console.WriteLine();
        }

        public static void PrintReport(List<Product> ProductList, Action<Product> Print)
        {
            foreach (Product product in ProductList)
            {
                Print(product);
            }
        }

        public static List<TResult> TransformProducts<TResult>(List<Product> ProductList, Func<Product, TResult> Transform)
        {
            List<TResult> results = new List<TResult>();
            foreach (Product product in ProductList)
            {
                results.Add(Transform(product));
            }
            return results;
        }

            public static List<Product> FilterProducts(List<Product> ProductList, Predicate<Product> IsMatch)
        {
            List<Product> MatchedProducts = new List<Product>();
            foreach (Product product in ProductList)
            {
                if (IsMatch(product)) MatchedProducts.Add(product);
            }
            return MatchedProducts;
        }



        static void Main(string[] args)
        {
            List<Product> electronics = SearchProducts(catalog, p => p.Category == "Electronics");

            PrintProductList(electronics, "Electronics");

            List<Product> productsUnder50 = SearchProducts(catalog, p => p.Price < 50);

            PrintProductList(productsUnder50, "Under $50");

            List<Product> inStock = SearchProducts(catalog, p => p.Stock > 0);

            PrintProductList(inStock, "In Stock");

            List<Product> clothesUnder100 = SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);

            PrintProductList(clothesUnder100, "Clothes Under $100");



            Console.WriteLine("--- Short Report ---");
            PrintReport(catalog, p =>
            {
                Console.WriteLine($"{p.Name} - ${p.Price}");
            });

            Console.WriteLine("--- Detailed Report ---");
            PrintReport(catalog, p =>
            {
                Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}");
            });


            var summaries = TransformProducts(catalog,
                p => $"{p.Name} (${p.Price})"
            );

            foreach (var s in summaries)
            {
                Console.WriteLine(s);
            }

            var labels = TransformProducts(catalog,
                p => p.Price > 100 ? "Expensive!" : "Affordable"
            );

            for (int i = 0; i < catalog.Count; i++)
            {
                Console.WriteLine($"{catalog[i].Name}: {labels[i]}");
            }

            List<Product> filteredProducts = FilterProducts(catalog, p => p.Stock < 20);

            foreach (Product product in filteredProducts)
            {
                Console.WriteLine($"[LOW STOCK] {product.Name}: only {product.Stock} left!");
            }

        }
    }
}


