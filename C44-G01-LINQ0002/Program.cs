namespace C44_G01_LINQ0002
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Element Operators
            int[] numbers1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var firstOutOfStock = ListGenerators.ProductList.First(p => p.UnitsInStock == 0);
            var expensiveProduct = ListGenerators.ProductList.FirstOrDefault(p => p.UnitPrice > 1000m);
            var secondGreaterThan5 = numbers1.Where(n => n > 5).Skip(1).First();
            #endregion
            #region Aggregate Operators
            int oddCount = numbers1.Count(n => n % 2 != 0);
            var customerOrders = ListGenerators.CustomerList.Select(c => new { c.CustomerID, c.Orders.Count });
            var categoryProducts = ListGenerators.ProductList.GroupBy(p => p.Category)
                .Select(g => new { g.Key, Count = g.Count() });
            int sum = numbers1.Sum();

            string[] words = File.ReadAllLines("dictionary_english.txt");
            int totalChars = words.Sum(w => w.Length);
            int shortest = words.Min(w => w.Length);
            int longest = words.Max(w => w.Length);
            double average = words.Average(w => w.Length);

            var stockPerCategory = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { g.Key, Total = g.Sum(p => p.UnitsInStock) });

            var minPricePerCategory = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { g.Key, MinPrice = g.Min(p => p.UnitPrice) });

            var cheapestProducts = from p in ListGenerators.ProductList
                                   group p by p.Category into g
                                   let min = g.Min(p => p.UnitPrice)
                                   select new { g.Key, Products = g.Where(p => p.UnitPrice == min) };
            #endregion
        }
    }
}
