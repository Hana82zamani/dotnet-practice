int [] productPrices = 
{
    120, 
    250, 
    380, 
    450, 
    600, 
    750
};
Span<int>spanProduct=productPrices.AsSpan(0,3);

foreach (var item in spanProduct)
{
    Console.WriteLine(item);
}

 Console.WriteLine("--------------------");

spanProduct[1]=999; // تغییر عنصر ارایه اصلی 

foreach (var item in productPrices)
{
    Console.WriteLine(item);
}
//  هم میشه خواند هم تغییر داد ارایه رو بدون اینکه کپی شهspan  در 
// نمیشه مقدار رو تغییر داد readonlyspan  اما در حالت 
