using System.Collections.ObjectModel;

List<string> product = new()
{
    "Laptop",
    "Mouse",
    "Monitor"
};

ReadOnlyCollection<string> readOnlyProduct =
    product.AsReadOnly();

foreach (var item in readOnlyProduct)
{
    Console.WriteLine(item);
}

Console.WriteLine(readOnlyProduct.Count);

// تبدیل به ICollection برای بررسی IsReadOnly
ICollection<string> collection = product;
ICollection<string> readOnlyCollection = readOnlyProduct;

Console.WriteLine(collection.IsReadOnly);           // False
Console.WriteLine(readOnlyCollection.IsReadOnly);    // True

product.Add("Keyboard");

Console.WriteLine(readOnlyProduct.Count); // 4