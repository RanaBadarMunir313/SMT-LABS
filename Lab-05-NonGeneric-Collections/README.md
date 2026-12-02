# Lab 05: Collections of Classes (Non-Generic)

## Objective
Store objects with three private numbers, a constructor and a display function in five non-generic collections.

## Collections
| Collection | Purpose |
| --- | --- |
| ArrayList | Dynamic indexed collection. |
| Hashtable | Stores key-value pairs; lookup by key. |
| SortedList | Stores key-value pairs sorted by key. |
| Stack | Last in, first out (LIFO). |
| Queue | First in, first out (FIFO). |

## Procedure
Create NumberData with three private integers (a, b, c), a parameterized constructor and Display(). Create two objects and add both to each collection. Retrieve and display one object from each collection. Non-generic collections store object references, so cast them back to NumberData.

## Program
```csharp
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
```

Source file: [Program.cs](Program.cs).

## Expected output
```text
ArrayList:
10 20 30
Hashtable:
40 50 60
SortedList:
10 20 30
Stack:
40 50 60
Queue:
10 20 30
```

Run: `dotnet run` in this folder.

## Result
All five required collection types store instances of the same class. The shown output is expected; the C# runtime was not available for execution.

## Viva (easy Roman Urdu)
ArrayList index se, Hashtable key se, SortedList sorted key se data nikalti hai. Stack mein aakhri item pehle, Queue mein pehli item pehle nikalti hai.
