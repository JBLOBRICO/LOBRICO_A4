using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RandomQuoteApi.Data;
using RandomQuoteApi.Models;

namespace RandomQuoteApi.Controllers;

[ApiController]
[Route("[controller]")] // Maps to /quotes
public class QuotesController : ControllerBase
{
    private readonly AppDbContext _context;

    public QuotesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /quotes?category=funny
    [HttpGet]
    public async Task<ActionResult<IEnumerable<QuoteDto>>> GetQuotes([FromQuery] string? category)
    {
        var query = _context.Quotes.Include(q => q.Category).AsQueryable();

        if (!string.IsNullOrEmpty(category) && category != "all")
        {
            query = query.Where(q => q.Category!.Name == category.ToLower());
        }

        var quotes = await query.ToListAsync();

        return quotes.Select(q => new QuoteDto
        {
            Id = q.Id,
            Text = q.Text,
            Author = q.Author,
            Category = q.Category!.Name
        }).ToList();
    }

    // POST: /quotes
    [HttpPost]
    public async Task<ActionResult<QuoteDto>> CreateQuote(CreateQuoteDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Text) || string.IsNullOrWhiteSpace(dto.Category))
        {
            return BadRequest("Text and Category are required.");
        }

        var categoryName = dto.Category.Trim().ToLower();

        // Automatic Categorization: Find or Create
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Name == categoryName);

        if (category == null)
        {
            category = new Category { Name = categoryName };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        var quote = new Quote
        {
            Text = dto.Text,
            Author = dto.Author,
            CategoryId = category.Id
        };

        _context.Quotes.Add(quote);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetQuotes), new { id = quote.Id }, new QuoteDto
        {
            Id = quote.Id,
            Text = quote.Text,
            Author = quote.Author,
            Category = category.Name
        });
    }
}