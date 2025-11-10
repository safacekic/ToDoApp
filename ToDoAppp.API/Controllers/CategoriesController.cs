using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoAppp.Infrastructure.Data;
using ToDoAppp.Domain.Entities;

[ApiController]
[Route("api/categories")]

public class CategoriesController : ControllerBase
{
    private readonly TodoDbContext _context;

    public CategoriesController(TodoDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _context.Categories.ToListAsync();
        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();
        return Ok(category);
    }
    //Kategori ekleme
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Category category)
    {
        if (category == null || string.IsNullOrWhiteSpace(category.Name))
            return BadRequest("Kategori bilgisi geçersiz.");

        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }
    
    //Kategori Silme
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
            return NotFound("Kategori bulunamadı.");

        // Silmeden önce bu kategoride todo varsa işlem yapılabilir
        var hasTodos = await _context.TodoItems.AnyAsync(t => t.CategoryId == id);
        if (hasTodos)
            return BadRequest("Bu kategoriye ait todo öğeleri olduğu için silinemez.");

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return Ok("Kategori başarıyla silindi.");
    }
}