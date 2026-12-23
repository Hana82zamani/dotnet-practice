
using System.Collections.Frozen;

HashSet<string> paymentMethods = new()
{
    "Cash",
    "Card",
   "Online"
};

FrozenSet<string>frozenPaymentMethods=
paymentMethods.ToFrozenSet();

Console.WriteLine(frozenPaymentMethods.Contains("Card"));
Console.WriteLine(frozenPaymentMethods.Contains("Crypto"));

paymentMethods.Add("doller cash");

Console.WriteLine(paymentMethods.Count);
Console.WriteLine(frozenPaymentMethods.Count);
