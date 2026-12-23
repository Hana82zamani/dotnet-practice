SortedDictionary<int, string> branches = new()
{
    [105] = "Shiraz",
    [101] = "Tehran",
    [103] = "Tabriz"
};

foreach (var item in branches)
{
    Console.WriteLine($"{item.Key}: {item.Value}");
}