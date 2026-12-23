int[] prices = { 120, 250, 380, 450, 600 };

ReadOnlySpan<int>spanPrice=prices.AsSpan(0,3);

foreach (var item in spanPrice)
{
    Console.WriteLine(item);
}

Console.WriteLine($"sum:{spanPrice[0]+spanPrice[1]+spanPrice[2]}");

// از هر دو روش میشه برای جمع استفاده کرد
int sum = 0;

foreach (int price in spanPrice)
{
    sum += price;
}

Console.WriteLine($"Sum: {sum}");