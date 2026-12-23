
using System.Collections.Frozen;

Dictionary<string, decimal> productPrices = new()
{
    {"P101", 25000000},
    {"P102", 8500000},
    {"P103", 1200000},
    {"P104", 45000000},

};

FrozenDictionary<string, decimal>frozenPrices=
productPrices.ToFrozenDictionary();

if (productPrices.TryGetValue("P102",out decimal Value))
{
    Console.WriteLine(Value);
}
else
{
    Console.WriteLine("Product not found!");
}

Console.WriteLine(frozenPrices.ContainsKey("P105"));

Dictionary<string, decimal> updatedPrices =
    new(productPrices);

updatedPrices.Add("P105", 3000000);

FrozenDictionary<string, decimal> newFrozenPrices =
    updatedPrices.ToFrozenDictionary(); // اضافع شدن 105

Console.WriteLine(productPrices["P101"]);
Console.WriteLine(frozenPrices["P101"]);

productPrices["P101"] = 30000000;// قیمت اصلی عوض شده اما قیمت در فروزن تغییر نکرده

foreach (var item in frozenPrices)
{
    Console.WriteLine($"{item.Key}:{item.Value}");
}

