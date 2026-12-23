LinkedList<string> link = new();

    link.AddLast("recive");
    link.AddLast("check");
    link.AddLast("ship");

LinkedListNode<string>node=link.Find("ship")!;

    link.AddBefore(node,"prepare");


link.Remove("check");
link.AddFirst("package");
link.AddLast("deliver");

foreach (var item in link)
{
    
    Console.WriteLine(item);
}
    
 Console.WriteLine(link.First?.Value);//اولین ایتم

 Console.WriteLine(link.Last?.Value);// اخرین ایتم 

 Console.WriteLine(link.First?.Next?.Value);// اولین ایتم بعد از اولین اتیم

