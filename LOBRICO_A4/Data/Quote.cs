using System.ComponentModel.DataAnnotations;

namespace RandomQuoteApi.Data;

public class Quote
{
    public int Id { get; set; } // Primary Key

    [Required]
    public string Text { get; set; } = string.Empty;

    [Required]
    public string Author { get; set; } = string.Empty;

    // Foreign Key linking to Category
    public int CategoryId { get; set; }

    // Navigation Property to access the Category object
    public Category? Category { get; set; }
}