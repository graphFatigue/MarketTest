using MarketTest.DAL.Entities;
using MarketTest.DAL.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketTest.DAL.Seed
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (await Task.FromResult(context.Clients.Any()))
            {
                return;
            }

            var clients = new List<Client>
            {
                new Client
                {
                    FirstName = "Olena",
                    LastName = "Shevchenko",
                    Patronymic = "Ivanivna",
                    BirthDate = new DateTime(1995, 3, 12).SetKindUtc(),
                    RegistrationDate = new DateTime(2023, 1, 10).SetKindUtc()
                },
                new Client
                {
                    FirstName = "Taras",
                    LastName = "Kovalenko",
                    Patronymic = "Petrovich",
                    BirthDate = new DateTime(1988, 11, 6).SetKindUtc(),
                    RegistrationDate = new DateTime(2022, 6, 15).SetKindUtc()
                },
                new Client
                {
                    FirstName = "Iryna",
                    LastName = "Bondar",
                    Patronymic = "Mykolayivna",
                    BirthDate = new DateTime(2000, 7, 25).SetKindUtc(),
                    RegistrationDate = new DateTime(2024, 2, 20).SetKindUtc()
                },
                new Client
                {
                    FirstName = "Petro",
                    LastName = "Lysenko",
                    Patronymic = "Serhiyovych",
                    BirthDate = new DateTime(1992, 12, 30).SetKindUtc(),
                    RegistrationDate = new DateTime(2021, 11, 5).SetKindUtc()
                }
            };

            await context.Clients.AddRangeAsync(clients);
            await context.SaveChangesAsync();

            var products = new List<Product>
            {
                new Product { Name = "Apple Gala", Article = "A001", Category = "Fruits", Price = 1.2m },
                new Product { Name = "Banana Cavendish", Article = "A002", Category = "Fruits", Price = 0.9m },
                new Product { Name = "Milk 1L", Article = "D001", Category = "Dairy", Price = 1.1m },
                new Product { Name = "Cheese 200g", Article = "D002", Category = "Dairy", Price = 3.5m },
                new Product { Name = "Brown Bread", Article = "B001", Category = "Bakery", Price = 1.0m },
                new Product { Name = "White Bread", Article = "B002", Category = "Bakery", Price = 0.95m },
                new Product { Name = "Chicken Fillet 1kg", Article = "M001", Category = "Meat", Price = 6.0m },
                new Product { Name = "Pork Chop 1kg", Article = "M002", Category = "Meat", Price = 5.5m },
                new Product { Name = "Tomato 1kg", Article = "V001", Category = "Vegetables", Price = 2.0m },
                new Product { Name = "Cucumber 1kg", Article = "V002", Category = "Vegetables", Price = 1.8m },
                new Product { Name = "Eggs 10pcs", Article = "D003", Category = "Dairy", Price = 2.2m },
                new Product { Name = "Orange Juice 1L", Article = "J001", Category = "Beverages", Price = 2.5m },
                new Product { Name = "Mineral Water 0.5L", Article = "W001", Category = "Beverages", Price = 0.8m },
                new Product { Name = "Butter 200g", Article = "D004", Category = "Dairy", Price = 2.9m },
                new Product { Name = "Chocolate Bar", Article = "S001", Category = "Sweets", Price = 1.5m }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();

            var bills = new List<Bill>();
            var baseDates = new[]
            {
                DateTime.UtcNow.AddDays(-1),
                DateTime.UtcNow.AddDays(-3),
                DateTime.UtcNow.AddDays(-7),
                DateTime.UtcNow.AddDays(-10),
                DateTime.UtcNow.AddDays(-15),
                DateTime.UtcNow.AddMonths(-1),
                DateTime.UtcNow.AddMonths(-2),
                DateTime.UtcNow.AddMonths(-3),
                DateTime.UtcNow.AddDays(-30),
                DateTime.UtcNow.AddDays(-60)
            };

            for (int i = 0; i < 10; i++)
            {
                var client = clients[i % clients.Count];
                var checkout = baseDates[i].SetKindUtc();

                var bill = new Bill
                {
                    Number = 1000 + i,
                    TotalSum = 0m, // will recompute after adding items
                    CheckoutDate = checkout,
                    Client = client
                };

                bills.Add(bill);
            }

            await context.Bills.AddRangeAsync(bills);
            await context.SaveChangesAsync();

            var rnd = new Random(42);
            var billItems = new List<BillItem>();

            int totalNeeded = 24;
            int added = 0;

            foreach (var bill in bills)
            {
                int itemsForThisBill = 1 + rnd.Next(0, 3);
                itemsForThisBill = Math.Min(itemsForThisBill, totalNeeded - added - (bills.Count - bills.IndexOf(bill) - 1));

                var chosenProductIds = new HashSet<int>();

                for (int j = 0; j < itemsForThisBill && added < totalNeeded; j++)
                {
                    int prodIndex;
                    do
                    {
                        prodIndex = rnd.Next(0, products.Count);
                    } while (chosenProductIds.Contains(products[prodIndex].Id));

                    chosenProductIds.Add(products[prodIndex].Id);

                    var quantity = 1 + rnd.Next(0, 5);

                    billItems.Add(new BillItem
                    {
                        Bill = bill,
                        Product = products[prodIndex],
                        Quantity = quantity
                    });

                    added++;
                }
            }

            while (added < totalNeeded)
            {
                var bill = bills[rnd.Next(0, bills.Count)];
                var prod = products[rnd.Next(0, products.Count)];

                if (billItems.Any(bi => bi.Bill == bill && bi.Product == prod))
                    continue;

                billItems.Add(new BillItem
                {
                    Bill = bill,
                    Product = prod,
                    Quantity = 1 + rnd.Next(0, 5)
                });
                added++;
            }

            await context.BillItems.AddRangeAsync(billItems);

            foreach (var bill in bills)
            {
                var items = billItems.Where(bi => bi.Bill == bill).ToList();
                bill.TotalSum = items.Sum(i => i.Product.Price * i.Quantity);
            }

            await context.SaveChangesAsync();
        }
    }
}
