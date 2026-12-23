using System.Collections.Immutable;

Dictionary<string, decimal> prices = new()
{
    { "Laptop", 45000000 },
    { "Mouse", 800000 },
    { "Monitor", 12000000 }
};
ImmutableDictionary<string , decimal>ImmutablePrice=prices.ToImmutableDictionary();

Console.WriteLine(prices["Laptop"]);

prices.Add("keyboard",2500000);

ImmutableDictionary<string, decimal> newPrices =
    ImmutablePrice.Add("Headphone", 1800000);

Console.WriteLine(prices.Count);

Console.WriteLine(newPrices.Count);


if (ImmutablePrice.TryGetValue("Mouse", out decimal value))
{
    Console.WriteLine($"VALUE: {value}");
}
else
{
    Console.WriteLine("Product not found!");
}

ImmutableDictionary<string, decimal> updatedPrices =
    ImmutablePrice.SetItem("Mouse", 1000000);// تغییر قیمت با set item

Console.WriteLine(ImmutablePrice["Mouse"]);

Console.WriteLine(updatedPrices["Mouse"]);