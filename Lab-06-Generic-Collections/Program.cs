using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> list = new List<int> { 10, 20 };
        Dictionary<int, string> dict = new Dictionary<int, string>();
        dict.Add(1, "Git");
        SortedList<int, string> sorted = new SortedList<int, string>();
        sorted.Add(2, "Queue"); sorted.Add(1, "Stack");
        Stack<int> stack = new Stack<int>();
        stack.Push(10); stack.Push(20);
        Queue<int> queue = new Queue<int>();
        queue.Enqueue(10); queue.Enqueue(20);

        Console.WriteLine("List: " + list[0]);
        Console.WriteLine("Dictionary: " + dict[1]);
        Console.WriteLine("SortedList: " + sorted.Values[0]);
        Console.WriteLine("Stack: " + stack.Pop());
        Console.WriteLine("Queue: " + queue.Dequeue());
    }
}
