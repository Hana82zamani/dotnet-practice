string username1 = "Hana";
string username2 = "";
string username3 = "   ";
string username4 = null;
Console.WriteLine(string.IsNullOrWhiteSpace(username1));
Console.WriteLine(string.IsNullOrWhiteSpace(username2));
Console.WriteLine(string.IsNullOrWhiteSpace(username3));
Console.WriteLine(string.IsNullOrWhiteSpace(username4));
Console.WriteLine(string.IsNullOrEmpty(username1)); // False
Console.WriteLine(string.IsNullOrEmpty(username2)); // True
Console.WriteLine(string.IsNullOrEmpty(username3)); // False
Console.WriteLine(string.IsNullOrEmpty(username4)); // True