PriorityQueue<string, int> tickets = new();

tickets.Enqueue("Internet problem",3);

tickets.Enqueue("Server is down",1);

tickets.Enqueue("Password reset",2);

Console.WriteLine(tickets.Dequeue());// چاپ و برسی درخواست با توجه ب الویت

Console.WriteLine(tickets.Peek());//برای مشاهده درخواست بعدی، بدون خارج کردن آن

Console.WriteLine(tickets.Count);//تعداد درخواست های باقی ماندع
