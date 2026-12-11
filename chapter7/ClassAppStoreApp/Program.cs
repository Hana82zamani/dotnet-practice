using ClassLibStoreApp.Models;
using ClassLibStoreApp.Services;

Product product = new()
{
Name="Laptop",
Price= 45000000
};
ProductService productService=new();

productService.ShowProduct(product);

