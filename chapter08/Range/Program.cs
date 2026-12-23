string[] products =
{
    "Laptop",
    "Mouse",
    "Keyboard",
    "Monitor",
    "Printer",
    "Scanner"
};


Range r1 = 0..3; //. سه محصول اول رو با Range

string[] range1 = products[r1];

foreach (string product in range1)
{
    Console.WriteLine(product);
}

Range r2 =3..; //سه محصول آخر رو با Range

string[] range2 = products[r2];

foreach (string product in range2)
{
    Console.WriteLine(product);
}

Range r3 =1..4;//محصول دوم تا چهارم رو با Range

string[] range3 = products[r3];

foreach (string product in range3)
{
    Console.WriteLine(product);
}