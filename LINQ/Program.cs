using LINQ.Models;
using static LINQ.DataSources.Source;

namespace LINQ
{
	internal class Program
	{
		static void Main(string[] args)
		{

			List<Product> ProductList = new List<Product>
{
	new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18.00M, UnitsInStock = 10 },
	new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19.00M, UnitsInStock = 0 },
	new Product { ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10.00M, UnitsInStock = 13 },
	new Product { ProductID = 4, ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments", UnitPrice = 21.35M, UnitsInStock = 0 },
	new Product { ProductID = 5, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31.00M, UnitsInStock = 31 },
	new Product { ProductID = 6, ProductName = "Konbu", Category = "Seafood", UnitPrice = 6.00M, UnitsInStock = 22 }
};

			//Q1
			var seafood = ProductList.Where(p => p.Category == "Seafood");
			foreach (var p in seafood)
				Console.WriteLine($"{p.ProductName}: {p.UnitPrice:C2}");
			//Q2
			var names = ProductList.Select(p => p.ProductName);
			foreach (var name in names)
				Console.WriteLine(name);

			//Q3
			var sortedByPrice = ProductList.OrderBy(p => p.UnitPrice);
			foreach (var p in sortedByPrice)
				Console.WriteLine($"{p.ProductName}: {p.UnitPrice:C2}");

			//Q4

			var midRange = ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

			//Q5
			var stockCondiments = ProductList.Where(p => p.Category == "Condiments" && p.UnitsInStock > 0);
			//Q6
			var productStatus = ProductList.Select(p => new
			{
				Name = p.ProductName,
				Price = p.UnitPrice,
				StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
			});

			foreach (var item in productStatus)
				Console.WriteLine($"{item.Name} - {item.Price:C2} ({item.StockStatus})");

			//Q7
			var indexedNames = ProductList.Select((p, index) => $"{index + 1}. {p.ProductName}");
			foreach (var line in indexedNames)
				Console.WriteLine(line);
			//Q8
			var sortedList = ProductList.OrderBy(p => p.Category)
							.ThenByDescending(p => p.UnitPrice);


			//Q9
			var beverages = ProductList.Where(p => p.Category == "Beverages")
						   .OrderByDescending(p => p.UnitsInStock);

			foreach (var p in beverages)
				Console.WriteLine($"{p.ProductName}: {p.UnitsInStock}");
			//Q10
			var lateOrders = from c in CustomerList
							 from o in c.Orders
							 where o.OrderDate.Year >= 1997
							 select new { c.CustomerID, o.OrderDate };


			//Q11
			var nameWithPos = ProductList.Select((p, i) => $"{i}. {p.ProductName}");

			//Q12
			string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

			var sortedArr = Arr.OrderBy(word => word.Length)
							   .ThenBy(word => word, StringComparer.OrdinalIgnoreCase);

			//Q13
			string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

			var result = digits.Where(d => d.Length > 1 && d[1] == 'i')
							   .Reverse();
			// Output: nine, eight, six, five








		} }
}


