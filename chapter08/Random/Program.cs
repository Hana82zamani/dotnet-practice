Random r = Random.Shared;

int number = r.Next(1, 101);

decimal discount=0;

decimal price = 1500000m;

decimal TotalP=0;

if (1<=number && number <= 20)
{
    discount=price*0.20m;
    TotalP=price-discount;

    Console.WriteLine($"number:{number} discount:20% total Price:{TotalP}");
}
else if (21<=number && number <=50)
{
    discount=price*0.10m;
    TotalP=price-discount;

    Console.WriteLine($"number:{number} discount:10% total Price:{TotalP}");
}else if(51<=number && number <= 100)
{
    discount=price*0m;
    TotalP=price-discount;

    Console.WriteLine($"number:{number} discount:0% total Price:{TotalP}");
}