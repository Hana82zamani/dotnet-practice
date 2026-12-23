Dictionary<string,int> inventory = new()
{
    {"p101",15},
    {"p102",8},
    {"p103",20},
    
};

if (inventory.TryGetValue("p102", out int number))
{
    Console.WriteLine(number);
}
else
{
    Console.WriteLine("Product not found!");
}
foreach (KeyValuePair<string,int> item in inventory)
{
    Console.WriteLine($"{item.Key}:{item.Value}");
}