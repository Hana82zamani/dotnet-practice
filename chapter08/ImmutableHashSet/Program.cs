using System.Collections.Immutable;

HashSet<string> categories = new()
{
    "Electronics",
    "Clothing",
    "Food",
    "Books"
};
ImmutableHashSet<string>ImmutableCategories=
categories.ToImmutableHashSet(); //ساخت یک مجموعه تغییرناچذیر

Console.WriteLine(categories.Count);
Console.WriteLine(ImmutableCategories.Count);

categories.Add("Furniture");// اضافه کردن ایتم به مجموعه اصلی


Console.WriteLine(categories.Count);
Console.WriteLine(ImmutableCategories.Count);

ImmutableHashSet<string>NewCategories=
ImmutableCategories.Add("Sports");// اضافه کردن ایتم به مجموعه تغییر ناپذیر جدید

ImmutableHashSet<string>NewCategories2=
ImmutableCategories.Remove("Food");// ساخت یک مجموعه جدید و حذف ایتم از اون

Console.WriteLine(categories.Contains("Food"));// برسی وجود ایتم غذا در مجموعه اصلی
