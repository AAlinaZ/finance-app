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
    public async Task<ActionResult<Transaction>> Create(TransactionDto dto)
    {
        if (dto.Amount <= 0)
            return BadRequest("Сумма должна быть больше нуля");

        if (dto.Type is not ("Income" or "Expense"))
            return BadRequest("Тип должен быть Income или Expense");

        if (string.IsNullOrWhiteSpace(dto.Category))
            return BadRequest("Категория обязательна");

        var transaction = new Transaction
        {
            Amount = dto.Amount,
            Date = dto.Date,
            Type = dto.Type,
            Category = dto.Category,
            Comment = dto.Comment
        };

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TransactionDto dto)
    {
        if (dto.Amount <= 0)
            return BadRequest("Сумма должна быть больше нуля");

        if (dto.Type is not ("Income" or "Expense"))
            return BadRequest("Тип должен быть Income или Expense");

        if (string.IsNullOrWhiteSpace(dto.Category))
            return BadRequest("Категория обязательна");

        var existing = await _db.Transactions.FindAsync(id);
        if (existing is null)
            return NotFound();

        existing.Amount = dto.Amount;
        existing.Date = dto.Date;
        existing.Type = dto.Type;
        existing.Category = dto.Category;
        existing.Comment = dto.Comment;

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