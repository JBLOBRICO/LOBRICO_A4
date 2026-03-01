using System.ComponentModel.DataAnnotations;

namespace RandomQuoteApi.Data;

public class Category
{
    public int Id { get; set; } // Primary Key

    [Required]
    public string Name { get; set; } = string.Empty; // Category name (e.g., "funny")

    // Navigation Property: One Category has many Quotes
    public List<Quote> Quotes { get; set; } = new();
}