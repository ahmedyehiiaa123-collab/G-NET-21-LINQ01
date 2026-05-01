using LINQ.Models;
using static LINQ.DataSources.Source;

namespace LINQ
{
	internal class Program
	{
		static void Main(string[] args)
		{
			//Q1
			var top3Expensive = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);

			//Q2
			var page2 = ProductList.Skip(5).Take(5);

			//Q3
			var cheapUntil25 = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);

			//Q4
			bool allSeafoodInStock = ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);

			//Q5
			int[] ids = { 3, 9, 13, 18 };
			bool containsNine = ids.Contains(9);

			//Q6
			var groupWithCount = ProductList.GroupBy(p => p.Category)
											.Select(g => new { Category = g.Key, Count = g.Count() });

			//Q7
			var namesByCategory = ProductList.GroupBy(p => p.Category)
											 .Select(g => new { Category = g.Key, Names = g.Select(p => p.ProductName) });

			//Q8
			var categoriesMoreThan3 = ProductList.GroupBy(p => p.Category)
												 .Where(g => g.Count() > 3)
												 .Select(g => g.Key);

			//Q9 (Query Syntax)
			var countryStats = from c in CustomerList
							   group c by c.Country into g
							   select new
							   {
								   Country = g.Key,
								   Count = g.Count(),
								   TotalValue = g.SelectMany(c => c.Orders).Sum(o => o.Total)
							   };

			//Q10
			int totalStock = ProductList.Sum(p => p.UnitsInStock);

			//Q11
			var minPrice = ProductList.Min(p => p.UnitPrice);
			var maxPrice = ProductList.Max(p => p.UnitPrice);

			//Q12
			var distinctCategories = ProductList.Select(p => p.Category).Distinct();

			//Q13
			int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
			int[] setB = { 3, 6, 9, 12, 15, 13 };
			var diffIds = setA.Except(setB);

			//Q14
			string[] list1 = { "Germany", "France", "UK", "Spain" };
			string[] list2 = { "france", "SPAIN", "Italy" };
			var diffCountries = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

			//Q15
			var productDict = ProductList.ToDictionary(p => p.ProductID);
			var p18 = productDict.ContainsKey(18) ? productDict[18] : null;

			//Q16
			var firstOver50 = ProductList.First(p => p.UnitPrice > 50);

			//Q17
			var firstOver500 = ProductList.FirstOrDefault(p => p.UnitPrice > 500);

			//Q18
			var row7 = Enumerable.Range(1, 12).Select(i => $"{i} * 7 = {i * 7}");

			//Q19
			var evens = Enumerable.Range(1, 30).Where(n => n % 2 == 0);

			//Q20
			var concatNames = ProductList.Take(3).Select(p => p.ProductName)
										 .Concat(CustomerList.Take(3).Select(c => c.CompanyName));

			//Q21
			var productCustomerPairs = ProductList.Zip(CustomerList, (p, c) => $"{p.ProductName} sold to {c.CompanyName}");




		} }
}


