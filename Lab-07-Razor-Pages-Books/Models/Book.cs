using System.ComponentModel.DataAnnotations;

namespace Lab07.Models;

public class Book
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = "";

    [Required, StringLength(100)]
    public string Author { get; set; } = "";

    [Range(typeof(decimal), "0.01", "999999.99")]
    public decimal Price { get; set; }
}
