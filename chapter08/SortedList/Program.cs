
List<decimal> prices = new()
{
    850000,
    250000,
    1200000,
    450000,
    700000
};

prices.Sort();

foreach (decimal price in prices)
{
    Console.WriteLine(price);
}

Console.WriteLine(prices[2]); 
// اگر بخوای با شمارنده خروجی بده
List<decimal> prices2 = new()
{
    850000,
    250000,
    1200000,
    450000,
    700000
};

prices2.Sort();

int index = 1;

foreach (decimal price in prices)
{
    Console.WriteLine($"{index}: {price}");
    index++;
}// ولی در این حالت از دیکشنری استفاده کن