using System.Reflection.Metadata.Ecma335;

namespace Assignment_2___AdvC_
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }

    }


    internal class Program
    {
        // Methods :
        #region Task 01
        // We made Product search function 
        // It takes list of products and Func<> which is delegate
        // we use Func<> to filter the products by selecting only products that achieve the condititon
        //public static List<Product> ProductSearch(List<Product> ProductList, Func<Product, bool> Search)
        //{

        //    List<Product> Products = new List<Product>();

            // we loop over the products 
            //foreach (var product in ProductList)
            //{
            //    // if the method return true then we will add it to the list
            //    if (Search(product))
            //        Products.Add(product);
            //}

            //// then we will return the products
            //return Products;
        //}
        #endregion

        #region Task 02
        // We will print a report
        // This takes a list of products and action<>
        // We choose action<> because the methis return void
        //public static void PrintReport(List<Product> ProductList, Action<Product> report) {

        //    // we will loop for the products in the list 
        //    foreach (var product in ProductList) {
        //        report(product);
        //    }
                
        //}
        #endregion

        #region Task 03
        // We make function to transform products
        // It takes list and func<> and return list of products
        // we used func<> beacause we want to transform product into another form
        //public static List<Product> TransformProducts(List<Product> ProductList, Func<Product , string > transform) {
        //    List<Product> Products = new List<Product>();

        //    foreach (var product in ProductList) {
        //        Products.Add(transform(product)); // ?
        //    }
        //    return Products;

        //}
        #endregion

        #region Task 04
        // We made product filteration function
        // It takes list of products and predicate and return list
        // We choose predicate <> beacuse have simple true / false opertaion here
        //public static List<Product> FilterProducts(List<Product> ProductList, Predicate<Product> filter) { 
        
        //List<Product > Products = new List<Product>();
        //    // we will loop over the list and put in the list products that return true
        //    foreach (var product in ProductList) { 
        //        if(filter(product))
        //            Products.Add(product);
        //    }
        //    return Products;
        //}

        #endregion

        static void Main(string[] args)
        {

            List<Product> catalog = new()
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150 }
            };



            #region Task 01

            //var electronics = ProductSearch(catalog, p => p.Category == "Electronics");
            //var productLessThan50 = ProductSearch(catalog, p => p.Price < 50);
            //var inStock = ProductSearch(catalog, p => p.Stock > 0);
            //var productLessThan100 = ProductSearch(catalog, p => p.Category == "Clothing" && p.Price < 100);

            //Console.WriteLine($"--Electonics-- \n {electronics}");
            //Console.WriteLine($"--Products Less Than 50$-- \n {productLessThan50}");
            //Console.WriteLine($"--In Stock-- \n {inStock}");
            //Console.WriteLine($"--Clothing Products less than 100$-- \n {productLessThan100}");

            #endregion

            #region Task 02

            //Console.WriteLine("============================================================================================================");
            //Console.WriteLine("--Short Report--");
            //PrintReport(catalog, p => Console.WriteLine($"{p.Name} - {p.Price}"));
            //Console.WriteLine("");
            //Console.WriteLine("--Detailed Report--");
            //PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price : {p.Price} | Stock : {p.Stock} "));

            #endregion

            #region Task 03

            //Console.WriteLine("============================================================================================================");

            // What is wrong here ??
            //Console.WriteLine("--Summary List--");
            //var summary = ProductSearch(catalog, p => $"{p.Name} ({p.Price})");

            //Console.WriteLine("Price Labels");
            //var priceLabel = ProductSearch(catalog, p => $"{p.Name}: {(p.Price > 100 ? "Expensive" : "Affordable")}");

            #endregion

            #region Task 04

            //Console.WriteLine("============================================================================================================");
            //var lowStock = FilterProducts(catalog, p => p.Stock < 20);
            //Console.WriteLine("-- LOW STOCK ALERT");
            //foreach (var p in lowStock) { 
            //Console.WriteLine($"[LOW STOCK] {p.Name} : only {p.Stock} Left !"); }

            #endregion
        }

    }

}
