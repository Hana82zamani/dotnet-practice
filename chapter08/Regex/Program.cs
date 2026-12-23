using System.Text.RegularExpressions;

string customerCode = "12345";

Regex checker = new(@"^\d+$");// یک Regex بساز که فقط اعداد را قبول کند

Console.WriteLine(checker.IsMatch(customerCode));

Regex checker2 = new(@"\D"); // یعنی دنبال کاراکتری بگرد که همش عدد نباشه

Console.WriteLine(checker2.IsMatch("123"));  // False
Console.WriteLine(checker2.IsMatch("12A"));  // True

Regex checker3 = new(@"\s");//یعنی وجود یک فضای خالی رو بررسی کن

Console.WriteLine(checker3.IsMatch("HanaDeveloper")); // False
Console.WriteLine(checker3.IsMatch("Hana Developer")); // True

Regex checker4 = new(@"\w");
//یعنی وجود حداقل یک کاراکتر کلمه‌ای رو بررسی کن مثل حروف، اعداد یا _

Console.WriteLine(checker4.IsMatch("@#$")); // False
Console.WriteLine(checker4.IsMatch("Hana")); // True

Regex checker5 = new(@".");//یعنی وجود یک کاراکتر معمولی رو بررسی کن

Console.WriteLine(checker5.IsMatch(""));    // False
Console.WriteLine(checker5.IsMatch("A"));   // True

Regex checker6 = new(@"[A-Z]");// با براکت میشه برای رشته محدودیت گذاشت

Console.WriteLine(checker6.IsMatch("Hana"));
Console.WriteLine(checker6.IsMatch("developer"));
Console.WriteLine(checker6.IsMatch("CSharp"));



Regex checker7 = new(@"[^A-Z]");//یعنی: حداقل یک کاراکتر پیدا کن که جزو حروف نباشه

Console.WriteLine(checker7.IsMatch("HANA"));
Console.WriteLine(checker7.IsMatch("Hana"));
Console.WriteLine(checker7.IsMatch("123"));


Regex checker8 = new(@"^\d{4}$");// یعنی کارکتر باید 4 رقم باشد 

Console.WriteLine(checker8.IsMatch("2026"));//true
Console.WriteLine(checker8.IsMatch("123"));//false
Console.WriteLine(checker8.IsMatch("12345"));//false
Console.WriteLine(checker8.IsMatch("20A6"));//false

Regex checker9 = new(@"^\d{3,}$");//یعنی رشته حداقل 3 رقم داشته باشه 

Console.WriteLine(checker9.IsMatch("12"));//false
Console.WriteLine(checker9.IsMatch("123"));//true
Console.WriteLine(checker9.IsMatch("123456"));//true
Console.WriteLine(checker9.IsMatch("12A45"));//flase

Regex checker10 = new(@"^\d{2,4}$");// یعنی بین 2 تا 4 رقم 

Console.WriteLine(checker10.IsMatch("5"));//false
Console.WriteLine(checker10.IsMatch("25"));//true
Console.WriteLine(checker10.IsMatch("256"));//true
Console.WriteLine(checker10.IsMatch("2568"));//true
Console.WriteLine(checker10.IsMatch("25689"));//false
Console.WriteLine(checker10.IsMatch("25A"));//false

Regex nameChecker = new Regex(@"^\p{L}+$");// یعنی فقط حروف باشد فارسی یا هر زبانی

Console.WriteLine(nameChecker.IsMatch("Hana"));
Console.WriteLine(nameChecker.IsMatch("حنانه"));
Console.WriteLine(nameChecker.IsMatch("Hana25"));
Console.WriteLine(nameChecker.IsMatch("Ali_Reza"));
Console.WriteLine(nameChecker.IsMatch("علی"));