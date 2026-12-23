HashSet<string> branchA = new()
{
    "Hana", "Ali", "Sara", "Reza"
};

HashSet<string> branchB = new()
{
    "Ali", "Sara", "Mina", "Amir"
};

branchA.IntersectWith(branchB);//نگه داشتن آیتم‌های مشترک دو مجموعه

Console.WriteLine("-----------------------------");

Console.WriteLine(branchA.Overlaps(branchB));//	بررسی وجود حداقل یک آیتم مشترک//true

Console.WriteLine("-----------------------------");
foreach (string item in branchA)
{
    Console.WriteLine(item);
}
Console.WriteLine("-----------------------------");

branchA.UnionWith(branchB);//ترکیب دو مجموعه بدون تکرار

foreach (string item in branchA)
{
    Console.WriteLine(item);
}

Console.WriteLine("-----------------------------");

Console.WriteLine(branchA.SetEquals(branchB));//بررسی برابر بودن کامل دو مجموعه//true

Console.WriteLine("-----------------------------");

Console.WriteLine("Before ExceptWith:");

foreach (string item in branchA)
{
    Console.WriteLine(item);
}

Console.WriteLine($"Count: {branchA.Count}");

branchA.ExceptWith(branchB);//	حذف آیتم‌های مجموعه دوم از مجموعه اول


foreach (string item in branchA)
{
    Console.WriteLine(item);
}
