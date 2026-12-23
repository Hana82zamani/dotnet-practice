string orderCode = "ORD-5832-2026";

string sub1=orderCode.Substring(4,4);
string sub2=orderCode.Substring(9,4);

Console.WriteLine($"order number:{sub1}");
Console.WriteLine($"year:{sub2}");