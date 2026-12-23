using System.Collections.Immutable;

List<string> products = new()
{
    "Laptop",
    "Mouse",
    "Monitor"
};

ImmutableList<string>immutableProduct=products.ToImmutableList();

Console.WriteLine(products.Count);

Console.WriteLine(immutableProduct.Count);

products.Add("keyboard");

Console.WriteLine(products.Count);

Console.WriteLine(immutableProduct.Count);

ImmutableList<string> newProduct = immutableProduct.Add("headphone");

Console.WriteLine(newProduct.Count);

ImmutableList<string> newProduct2= immutableProduct.Add("webcam");//4

Console.WriteLine(newProduct2.Count);

//ImmutableList<string> newProduct2 = newProduct.Add("webcam"); = 5
