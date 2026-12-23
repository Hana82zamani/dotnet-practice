Random r = Random.Shared;

string[] products =
{
    "Laptop",
    "Mouse",
    "Keyboard",
    "Monitor",
    "Headphone",
    "Printer"
};
string [] select=r.GetItems(
   choices: products,
    length:3
);
foreach (string product in select)
{
    Console.WriteLine(product);
}

Console.WriteLine("---------------------------");

r.Shuffle(products);

foreach (string product in products)
{
    Console.WriteLine(product);
}