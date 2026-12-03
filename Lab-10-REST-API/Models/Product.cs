using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab10.Models;

public class Product
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    [Column(TypeName = "decimal(18,2)")]
    [Range(typeof(decimal), "0.01", "999999.99")]
    public decimal Price { get; set; }
    [StringLength(300)]
    public string? Description { get; set; }
}

// Input model prevents clients from setting the generated database Id.
public class ProductInput
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    [Range(typeof(decimal), "0.01", "999999.99")]
    public decimal Price { get; set; }
    [StringLength(300)]
    public string? Description { get; set; }
}
