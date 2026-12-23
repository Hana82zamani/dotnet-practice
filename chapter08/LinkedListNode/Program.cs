
LinkedList<string>orders=new();

orders.AddLast("Receive");
orders.AddLast("Check");
orders.AddLast("Prepare");
orders.AddLast("Package");
orders.AddLast("Ship");


// حرکت از اول به آخر
 LinkedListNode<string>? current = orders.First;

 while(current is not null)
{
    Console.WriteLine(current.Value);

    current=current.Next;
}

// حرکت از آخر به اول
current = orders.Last;

while (current != null)
{
    Console.WriteLine(current.Value);

    current = current.Previous;
}


