using ClassLibStoreApp.Models;

namespace ClassLibStoreApp.Services;

public class ProductService
{
 public void ShowProduct(Product product)
    {
        Console.WriteLine($"{product.Name} = {product.Price}");
    }

}
