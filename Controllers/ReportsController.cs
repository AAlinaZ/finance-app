using FinanceApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReportsController(AppDbContext db) => _db = db;

    // GET /api/reports/summary?from=...&to=...
    [HttpGet("summary")]
    public async Task<ActionResult<object>> GetSummary(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        var query = _db.Transactions.AsQueryable();

        if (from.HasValue) query = query.Where(t => t.Date >= from.Value.Date);
        if (to.HasValue) query = query.Where(t => t.Date <= to.Value.Date);

        var list = await query.ToListAsync();

        var income = list.Where(t => t.Type == "Income").Sum(t => t.Amount);
        var expense = list.Where(t => t.Type == "Expense").Sum(t => t.Amount);

        var byCategory = list
            .Where(t => t.Type == "Expense")
            .GroupBy(t => t.Category)
            .Select(g => new { category = g.Key, total = g.Sum(t => t.Amount) })
            .OrderByDescending(x => x.total)
            .ToList();

        return Ok(new
        {
            income,
            expense,
            balance = income - expense,
            byCategory
        });
    }
}