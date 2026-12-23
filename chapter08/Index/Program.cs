string[] orders =
{
    "ORD-101",
    "ORD-102",
    "ORD-103",
    "ORD-104",
    "ORD-105",
    "ORD-106"
};
Console.WriteLine(orders[1]);//پیدا کردن عنصر دوم ارایه 

Console.WriteLine(orders[^1]);// اولین عنصر ارایه از انتها

Console.WriteLine(orders[^2]);//دومین عنصر از انتها

Index position=3;// جدید از ابتدا index  ساخت  
Console.WriteLine(orders[position]);


Index position2= ^3 ;// جدید از انتها index  ساخت
Console.WriteLine(orders[position2]);

