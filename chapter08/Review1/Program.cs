int[] prices =
{
    250000,
    450000,
    180000,
    700000,
    320000,
    450000
};

int sum=0;

for(int i = 0; i < prices.Length; i++)
{
    sum+=prices[i];

}
Console.WriteLine($"sum:{sum}");

double ave=(double)sum/prices.Length;
Console.WriteLine($"average:{ave}");


int min=prices.Min();
int max=prices.Max();

Console.WriteLine($"Min: {min}");
Console.WriteLine($"Max: {max}");

prices.Sort();

Console.WriteLine(prices[^1]);
