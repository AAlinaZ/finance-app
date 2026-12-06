using FinanceApp.Data;
using FinanceApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public TransactionsController(AppDbContext db) => _db = db;

    // GET /api/transactions?from=2025-01-01&to=2025-12-31&type=Expense&category=Еда
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Transaction>>> GetAll(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? type,
        [FromQuery] string? category)
    {
        var query = _db.Transactions.AsQueryable();

        if (from.HasValue)
            query = query.Where(t => t.Date >= from.Value.Date);
        if (to.HasValue)
            query = query.Where(t => t.Date <= to.Value.Date);
        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(t => t.Type == type);
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(t => t.Category == category);

        var list = await query.OrderByDescending(t => t.Date).ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Transaction>> GetById(int id)
    {
        var item = await _db.Transactions.FindAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Transaction>> Create(Transaction transaction)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (transaction.Type is not ("Income" or "Expense"))
            return BadRequest("Тип должен быть Income или Expense");

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Transaction transaction)
    {
        if (id != transaction.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = await _db.Transactions.FindAsync(id);
        if (existing is null)
            return NotFound();

        existing.Amount = transaction.Amount;
        existing.Date = transaction.Date;
        existing.Type = transaction.Type;
        existing.Category = transaction.Category;
        existing.Comment = transaction.Comment;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Transactions.FindAsync(id);
        if (item is null)
            return NotFound();

        _db.Transactions.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}