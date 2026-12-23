
decimal price = 250000;
int quantity = 3;
decimal Total=price*quantity;
decimal Tax=Total*0.09m;
decimal TotalPrice=Total+(Total*0.09m);
Console.WriteLine($"Product Price:{price}");
Console.WriteLine($"Quantity:{quantity}");
Console.WriteLine($"Subtotal:{Total}");
Console.WriteLine($"Tax:{Tax}");
Console.WriteLine($"Final Price:{TotalPrice}");
 