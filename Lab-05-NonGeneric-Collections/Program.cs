using System;
using System.Collections;

class NumberData
{
    private int a, b, c;
    public NumberData(int a, int b, int c)
    { this.a = a; this.b = b; this.c = c; }
    public void Display()
    { Console.WriteLine($"{a} {b} {c}"); }
}

class Program
{
    static void Main()
    {
        NumberData x = new NumberData(10, 20, 30);
        NumberData y = new NumberData(40, 50, 60);
        ArrayList arr = new ArrayList { x, y };
        Hashtable hash = new Hashtable { { "A", x }, { "B", y } };
        SortedList sorted = new SortedList { { 2, y }, { 1, x } };
        Stack stack = new Stack(); stack.Push(x); stack.Push(y);
        Queue queue = new Queue(); queue.Enqueue(x); queue.Enqueue(y);

        Console.WriteLine("ArrayList:"); ((NumberData)arr[0]).Display();
        Console.WriteLine("Hashtable:"); ((NumberData)hash["B"]).Display();
        Console.WriteLine("SortedList:"); ((NumberData)sorted.GetByIndex(0)).Display();
        Console.WriteLine("Stack:"); ((NumberData)stack.Pop()).Display();
        Console.WriteLine("Queue:"); ((NumberData)queue.Dequeue()).Display();
    }
}
