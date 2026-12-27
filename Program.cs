using LINQ02.Models;

namespace LINQ02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Q1 

            var result1 = Source.ProductList
                .OrderByDescending(p => p.UnitPrice)
                .Take(3);

            foreach (var p in result1)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");


            // Q2

            var result2 = Source.ProductList
                .Skip(5)
                .Take(5);

            foreach (var p in result2)
                Console.WriteLine(p.ProductName);


            // Q3

            var result3 = Source.ProductList
                .OrderBy(p => p.UnitPrice)
                .TakeWhile(p => p.UnitPrice < 25);

            foreach (var p in result3)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");


            // Q4

            bool result4 = Source.ProductList
                .Where(p => p.Category == "Seafood")
                .All(p => p.UnitsInStock > 0);

            Console.WriteLine(result4);


            // Q5

            int[] ids = { 3, 9, 13, 18 };

            bool result5 = ids.Contains(9);

            Console.WriteLine(result5);


            // Q6

            var result6 = Source.ProductList
                .GroupBy(p => p.Category);

            foreach (var group in result6)
            {
                Console.WriteLine($"{group.Key} - {group.Count()}");
            }


            // Q7

            var result7 = Source.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    ProductNames = g.Select(p => p.ProductName)
                });

            foreach (var group in result7)
            {
                Console.WriteLine(group.Category);

                foreach (var name in group.ProductNames)
                    Console.WriteLine(name);
            }


            // Q8

            var result8 = Source.ProductList
                .GroupBy(p => p.Category)
                .Where(g => g.Count() > 3);

            foreach (var group in result8)
                Console.WriteLine($"{group.Key} - {group.Count()}");


            // Q9

            var result9 =
                from customer in Source.CustomerList
                group customer by customer.Country into g
                select new
                {
                    Country = g.Key,
                    Count = g.Count(),
                    TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
                };

            foreach (var item in result9)
            {
                Console.WriteLine($"{item.Country} - {item.Count} - {item.TotalOrderValue}");
            }


            // Q10 

            var result10 = Source.ProductList
                .Sum(p => p.UnitsInStock);

            Console.WriteLine(result10);


            // Q11

            var cheapest = Source.ProductList
                .Min(p => p.UnitPrice);

            var expensive = Source.ProductList
                .Max(p => p.UnitPrice);

            Console.WriteLine($"Cheapest: {cheapest}");
            Console.WriteLine($"Most Expensive: {expensive}");


            // Q12

            var result12 = Source.ProductList
                .Select(p => p.Category)
                .Distinct();

            foreach (var category in result12)
                Console.WriteLine(category);


            // Q13

            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };

            var result13 = setA.Except(setB);

            foreach (var id in result13)
                Console.WriteLine(id);


            // Q14

            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };

            var result14 = list1.Except(
                list2,
                StringComparer.OrdinalIgnoreCase
            );

            foreach (var country in result14)
                Console.WriteLine(country);


            // Q15

            Dictionary<int, Product> result15 = Source.ProductList
                .ToDictionary(p => p.ProductID);

            var product = result15[18];

            Console.WriteLine(product);


            // Q16 

            var result16 = Source.ProductList
                .First(p => p.UnitPrice > 50);

            Console.WriteLine(result16.ProductName);


            // Q17

            var result17 = Source.ProductList
                .FirstOrDefault(p => p.UnitPrice > 500);

            if (result17 != null)
                Console.WriteLine(result17.ProductName);
            else
                Console.WriteLine("No product found");


            // Q18 

            var result18 = Enumerable.Range(1, 10)
                .Select(n => 7 * n);

            foreach (var number in result18)
                Console.WriteLine(number);


            // Q19

            var result19 = Enumerable.Range(1, 30)
                .Where(n => n % 2 == 0);

            foreach (var number in result19)
                Console.WriteLine(number);


            // Q20

            var result20 = Source.ProductList
                .Take(3)
                .Select(p => p.ProductName)
                .Concat(
                    Source.CustomerList
                        .Take(3)
                        .Select(c => c.CustomerName)
                );

            foreach (var name in result20)
                Console.WriteLine(name);


            // Q21 

            var result21 = Source.ProductList
                .Zip(Source.CustomerList,
                    (p, c) => $"{p.ProductName} sold to {c.CustomerName}");

            foreach (var item in result21)
                Console.WriteLine(item);

        }
    }
}
