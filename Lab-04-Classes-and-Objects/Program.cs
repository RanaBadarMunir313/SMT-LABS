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
