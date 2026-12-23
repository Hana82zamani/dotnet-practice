string products = "Laptop,Mouse,Keyboard,Monitor";

string [] productname=products.Split(',');

foreach (string product in productname)
{
    Console.WriteLine(product);
}
//  برای جدا کردن کلمات در یک متن استفاده میکنیمsplit از