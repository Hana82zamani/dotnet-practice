LinkedList<int>number=new();

number.AddLast(10);
number.AddLast(20);
number.AddLast(30);
number.AddLast(40);

LinkedListNode<int>?num=number.Last;

while(num is not null)
{
    Console.WriteLine(num.Value);
    num=num.Previous;

}// از اخر به اول نوشته شد