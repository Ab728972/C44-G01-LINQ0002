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
            #region Set Operators
            var uniqueCategories = ListGenerators.ProductList.Select(p => p.Category).Distinct();
            var productLetters = ListGenerators.ProductList.Select(p => p.ProductName[0]);
            var customerLetters = ListGenerators.CustomerList.Select(c => c.CompanyName[0]);
            var uniqueLetters = productLetters.Union(customerLetters).Distinct();
            var commonLetters = productLetters.Intersect(customerLetters);
            var productOnlyLetters = productLetters.Except(customerLetters);

            var productLast3 = ListGenerators.ProductList
                .Select(p => p.ProductName.Length >= 3 ? p.ProductName.Substring(p.ProductName.Length - 3) : p.ProductName);
            var customerLast3 = ListGenerators.CustomerList
                .Select(c => c.CompanyName.Length >= 3 ? c.CompanyName.Substring(c.CompanyName.Length - 3) : c.CompanyName);
            var allLast3 = productLast3.Concat(customerLast3);
            #endregion
            #region Partitioning Operators
            var waOrders = ListGenerators.CustomerList
                .Where(c => c.Region == "WA")
                .SelectMany(c => c.Orders);
            var first3 = waOrders.Take(3);
            var skip2 = waOrders.Skip(2);
            var takeWhile = numbers1.TakeWhile((n, i) => n >= i);
            var skipWhile1 = numbers1.SkipWhile(n => n % 3 != 0);
            var skipWhile2 = numbers1.SkipWhile((n, i) => n >= i);
            #endregion
            #region Quantifiers
            bool hasEi = words.Any(w => w.Contains("ei"));
            var outOfStockGroups = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Where(g => g.Any(p => p.UnitsInStock == 0));
            var allInStockGroups = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Where(g => g.All(p => p.UnitsInStock > 0));
            #endregion
            #region Grouping Operators
            List<int> nums = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            var remainderGroups = nums.GroupBy(n => n % 5);
            var letterGroups = words.GroupBy(w => w[0]);
            string[] anagrams = { "from", "salt", "earn", "last", "near", "form" };
            var anagramGroups = anagrams.GroupBy(w => new string(w.OrderBy(c => c).ToArray()));
            #endregion

            #region Transformation Operators
            var names = ListGenerators.ProductList.Select(p => p.ProductName);
            var caseWords = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            var productInfo = ListGenerators.ProductList
                .Select(p => new { p.ProductID, p.ProductName, Price = p.UnitPrice });
            var positionMatches = numbers1.Select((n, i) => n == i);
            #endregion
        }
    }
}
