# Lab 04: Classes and Objects in C#

## Objective
Create a class, initialize private data using a constructor, and call a method using an object.

## Concept
A class is a blueprint. An object is an instance of that class. A constructor initializes an object's data. Private fields can only be accessed directly inside the class.

## Procedure
1. Create a C# Console Application.
2. Create the DigestNote class with private title and text fields.
3. Write a constructor that initializes both fields.
4. Create a Display() method and call it using an object in Main().

## Program
```csharp
using System;

class DigestNote
{
    private string title;
    private string text;

    public DigestNote(string title, string text)
    {
        this.title = title;
        this.text = text;
    }

    public void Display()
    {
        Console.WriteLine(title + ": " + text);
    }
}

class Program
{
    static void Main()
    {
        DigestNote note = new DigestNote("Git", "Tracks changes");
        note.Display();
    }
}
```

Source file: [Program.cs](Program.cs).

## Expected output
```text
Git: Tracks changes
```

Run instructions: `dotnet run` from this folder, or open the project in Visual Studio with the .NET 8 SDK.

## Result
The example demonstrates class, object, constructor, private fields and a public method. Output shown is expected, not an executed C# result.

## Viva (easy Roman Urdu)
Class naqsha hota hai, object us naqshay se banne wali cheez. Constructor object bante hi data set karta hai. Display function data screen par dikhata hai.
