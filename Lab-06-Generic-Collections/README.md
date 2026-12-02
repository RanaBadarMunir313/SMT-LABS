# Lab 06: Collections in C# (Generic Example)

## Objective
Understand generic collections and their type-safe operations.

## Concept
Generic collections specify a type (for example, List<int>) and avoid explicit casts when retrieving values. List<T>, Dictionary<TKey,TValue>, SortedList<TKey,TValue>, Stack<T> and Queue<T> are in System.Collections.Generic.

## Procedure
1. Create a C# console application and import System.Collections.Generic.
2. Insert sample integers or strings into each collection.
3. Retrieve values by index, key, sorted order, Pop() and Dequeue().

## Program
```csharp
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
```

Source file: [Program.cs](Program.cs).

## Expected output
```text
List: 10
Dictionary: Git
SortedList: Stack
Stack: 20
Queue: 10
```

Run: `dotnet run` in this folder.

## Result
The example demonstrates five generic collections with type safety. This is a provisional exercise for Lab 6; expected output has not been executed.

## Viva (easy Roman Urdu)
Generic collection mein data type pehle se batate hain, jaise List<int>. Is se galat type ka data add nahi hota aur casting ki zaroorat kam hoti hai.

## Teacher-supplied tutorial links (not accessible for verification)
- https://www.youtube.com/watch?v=pH7E-GM8HjE&list=PLuaUk5E7H3KbG8nO5JSf95m4lIyiSjzQo
