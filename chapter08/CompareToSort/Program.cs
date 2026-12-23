using CompareToSortLib;

List<Product> products = new()
{
    new Product { Name = "Laptop", Price = 45000000 },
    new Product { Name = "Mouse", Price = 500000 },
    new Product { Name = "Monitor", Price = 12000000 },
    new Product { Name = "Keyboard", Price = 2500000 }
};

products.Sort();

foreach (Product item in products)
{
    Console.WriteLine($"{item.Name}: {item.Price:N0}");
}