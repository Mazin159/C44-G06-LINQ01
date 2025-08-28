using Demo01;
using Demo01.Data;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using static Demo01.ListGenerator;
namespace LinqDemo
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            #region LINQ – Transformation Operators
            //q1

            //var ProductName = ProductList.Select(product => product.ProductName);
            //foreach (var item in ProductName)
            //{
            //    Console.WriteLine(item);
            //}
            //------------------------------------------------------------------------------
            //Q2
            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var WordsEdit = words.Select(word => new
            //{
            //    lower = word.ToLower(),
            //    upper = word.ToUpper()
            //});

            //foreach (var item in WordsEdit) {

            //    Console.WriteLine(item.lower);
            //}
            //-------------------------------------------------------------------------------
            //Q3

            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var NumbersPairs = from a in numbersA
            //            from b in numbersB
            //            where a < b
            //            select new { A = a, B = b };

            //foreach (var pair in NumbersPairs)
            //{
            //    Console.WriteLine($"{pair.A} is less than {pair.B}");
            //}
            //-------------------------------------------------------------------------------
            //Q4

            //    List<Order> orders = new List<Order>
            //{
            //    new Order { OrderID = 1, Total = 250.00m },
            //    new Order { OrderID = 2, Total = 800.00m },
            //    new Order { OrderID = 3, Total = 120.50m },
            //    new Order { OrderID = 5, Total = 400.00m },
            //    new Order { OrderID = 6, Total = 750.00m },
            //    new Order { OrderID = 44, Total = 60.00m },
            //    new Order { OrderID = 232, Total = 90500.00m}
            //};

            //    var OrdersLessThan500 = from order in orders
            //                      where order.Total < 500.00m
            //                      select order;

            //    foreach (var order in OrdersLessThan500)
            //    {
            //        Console.WriteLine($"[Order] {order.OrderID}  [total] {order.Total}");
            //    }

            //-------------------------------------------------------------------------------
            //Q5

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var Matches = Arr.Select((value, index) => new
            //{
            //    Value = value,
            //    Index = index,
            //    Match = value == index
            //});

            //foreach (var item in Matches)
            //{
            //    Console.WriteLine($"{item.Value} at index {item.Index} => {item.Match}");
            //}


            #endregion

            #region LINQ - Restriction Operators><

            //------------------------------------------------------------------------------
            //Q1

            //var OutOfStock = ProductList.Where(product => product.UnitsInStock == 0);

            //foreach (var item in OutOfStock)
            //{
            //    Console.WriteLine(item);
            //}
            //------------------------------------------------------------------------------
            //Q2

            //var ProductMoreThan3U = ProductList.Where(product => product.UnitsInStock > 0 && product.UnitPrice > 3.0m);

            //foreach (var product in ProductMoreThan3U)
            //{
            //    Console.WriteLine(product.UnitPrice);
            //}
            //------------------------------------------------------------------------------
            //Q3

            //int[] Arr = { 3, 4, 2, 0, 1, 5, 6 };

            //var Matches = Arr
            //              .Select((value, index) => new { Value = value, Index = index })
            //              .Where(x => x.Value == x.Index);

            //foreach (var item in Matches)
            //{
            //    Console.WriteLine($"Value {item.Value} at Index {item.Index}");
            //}

            //------------------------------------------------------------------------------
            //Q4


            //var result = from product in ProductList
            //             select new
            //             {
            //                    product.ProductName,
            //                 Price = product.UnitPrice,
            //                 Stock = product.UnitsInStock
            //             };

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.ProductName} - Price: {item.Price}$ - Stock: {item.Stock}");
            //}
            //------------------------------------------------------------------------------
            //Q5

            //    List<Order> orders = new List<Order>
            //{
            //    new Order { OrderID = 1, OrderDate = new DateTime(1997, 5, 10) },
            //    new Order { OrderID = 2, OrderDate = new DateTime(1998, 1, 15) },
            //    new Order { OrderID = 3, OrderDate = new DateTime(1900, 6, 20) }
            //    ,
            //    new Order { OrderID = 6, OrderDate = new DateTime(2012, 6, 10) }
            //    ,
            //    new Order { OrderID = 9, OrderDate = new DateTime(2023, 6, 2) }
            //    ,
            //    new Order { OrderID = 5, OrderDate = new DateTime(2034, 4, 13) }
            //};

            //    var recentOrders = from o in orders
            //                       where o.OrderDate.Year >= 1998
            //                       select o;

            //    foreach (var order in recentOrders)
            //    {
            //        Console.WriteLine($"Order {order.OrderID} - Date: {order.OrderDate.ToShortDateString()}");
            //    }


            #endregion

            #region LINQ - Ordering Operators
            //------------------------------------------------------------------------------
            //Q1

            //var sortedByName = ProductList.OrderBy(p => p.ProductName);

            //foreach (var product in sortedByName)
            //{
            //    Console.WriteLine(product.ProductName);
            //}
            //------------------------------------------------------------------------------
            //Q2

            var sortedByStock = ProductList.OrderByDescending(p => p.UnitsInStock);

            foreach (var product in sortedByStock)
            {
                Console.WriteLine($"{product.ProductName} - {product.UnitsInStock}");
            }

            #endregion


        }
    }
}
