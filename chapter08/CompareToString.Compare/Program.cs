string product1 = "Apple";
string product2 = "Banana";
string product3 = "apple";

Console.WriteLine(product1.CompareTo(product2));
Console.WriteLine(string.Compare(product1,product2));
Console.WriteLine(string.Compare(product1,product3));
Console.WriteLine(string.Compare(
product1,product3,StringComparison.InvariantCultureIgnoreCase));
