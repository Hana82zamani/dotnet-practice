using System.Collections.ObjectModel;

List<string> orders = new()
{
    "Order-101",
    "Order-102",
    "Order-103"
};
ReadOnlyCollection<string>ReadOnlyOrders=orders.AsReadOnly();

orders.Add("Order-104");

Console.WriteLine(ReadOnlyOrders.Count);

foreach (var item in ReadOnlyOrders)
{
    Console.WriteLine(item);
}
///ReadOnlyOrders.Add("order-105");// این کد خطا میدهد