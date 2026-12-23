using System;
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }   
    public string category { get; set; }//electronics ,food,books
    public double Price { get; set; }
    public int Stock { get; set; }
}
class Program
{
    static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> result = new List<Product>();
        foreach (Product p in products)
        {
            if (filter(p))
            {
                result.Add(p);
            }
        }
        return result;
    }

    static void PrintSearchResults(string title,List<Product> products)
    {
        Console.WriteLine($"--- {title} ---");
        foreach (Product p in products)
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
        Console.WriteLine();
    }

    static void PrintReport(List<Product> products, Action<Product> action)
    {

        foreach (Product p in products)
        {
            action(p);
        }
    }

    static List<string> TransformProducts(List<Product> products, Func<Product, string > transform)
    {
        List<string> result = new List<string>();
        foreach (Product p in products)
        {
            result.Add(transform(p));
        }
        return result;
    }

    static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
    {
        List<Product> result = new List<Product>();
        foreach (Product p in products)
        {
            if (condition(p))
            {
                result.Add(p);
            }

        }
        return result;
    }

    static void Main()
    {
        List<Product> catalog = new()
        {
            new Product { Id=1,  Name="Laptop",       category="Electronics", Price=1200, Stock=10 },
            new Product { Id=2,  Name="Phone",        category="Electronics", Price=800,  Stock=25 },
            new Product { Id=3,  Name="T-Shirt",      category="Clothing",    Price=30,   Stock=100 },
            new Product { Id=4,  Name="Jeans",        category="Clothing",    Price=60,   Stock=50 },
            new Product { Id=5,  Name="Chocolate",    category="Food",        Price=5,    Stock=200 },
            new Product { Id=6,  Name="Coffee Beans", category="Food",        Price=15,   Stock=80 },
            new Product { Id=7,  Name="C# Book",      category="Books",       Price=45,   Stock=30 },
            new Product { Id=8,  Name="Novel",        category="Books",       Price=20,   Stock=60 },
            new Product { Id=9,  Name="Headphones",   category="Electronics", Price=150,  Stock=40 },
            new Product { Id=10, Name="Jacket",       category="Clothing",    Price=120,  Stock=15 }
        };

     
        PrintSearchResults("Electronics",
            SearchProducts(catalog, p => p.category == "Electronics"));

        PrintSearchResults("Under $50",
            SearchProducts(catalog, p => p.Price < 50));

        PrintSearchResults("In Stock",
            SearchProducts(catalog, p => p.Stock > 0));

        PrintSearchResults("Clothing Under $100",
            SearchProducts(catalog, p => p.category == "Clothing" && p.Price < 100));

        

        Console.WriteLine("--- Short Report ---");
        PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
        Console.WriteLine();



        Console.WriteLine("--- Detailed Report ---");
        PrintReport(catalog, p =>
            Console.WriteLine($"[{p.category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
        Console.WriteLine();


       
        Console.WriteLine("--- Summary List ---");
        List<string> summaries = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
        foreach (string s in summaries)
            Console.WriteLine(s);
        Console.WriteLine();



        Console.WriteLine("--- Price Labels ---");
        List<string> labels = TransformProducts(catalog,
            p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
        foreach (string l in labels)
            Console.WriteLine(l);
        Console.WriteLine();


        
        Console.WriteLine("--- Low-Stock Alert ---");
        List<Product> lowStock = FilterProducts(catalog, p => p.Stock < 20);
        foreach (Product p in lowStock)
            Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
    }

    
}

    

