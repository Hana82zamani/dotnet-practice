string email = "customer@gmail.com";
int position1=email.IndexOf('@');
int position2=email.IndexOf('.');
int position3=email.IndexOf('$');
Console.WriteLine($"@ position:{position1}");
Console.WriteLine($". position:{position2}");
Console.WriteLine($"$ position:{position3}");// -1
// (-1) = اگر یک کرکتر وجود نداشته باشه 
// موقعیت یک کرکتر رانمایش میده indexof 
//برسی کردن حضور یک کرکتر 