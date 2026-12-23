decimal[] sales =
{
    250000m,
    450000m,
    1250000m,
    800000m,
    350000m
};
    decimal total=0;
    decimal average=0;

foreach (decimal sale in sales)
{
     total+=sale;
    average = total / sales.Length; 
  
}

Console.WriteLine($"total price: {total}");
Console.WriteLine($"average:{average}");


Random r = Random.Shared;
int number = r.Next(100000,2000000);

Console.WriteLine($"random price:{number}");

Guid Id = Guid.NewGuid();

Console.WriteLine($"Guid:{Id}");
Console.WriteLine($"quantity:{sales.Length}");