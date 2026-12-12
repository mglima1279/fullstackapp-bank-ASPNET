using app_bank.Controllers.Services;
using app_bank.Models;
using app_bank.Models.DTOs;
using app_bank.Models.DTOs.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace app_bank.Controllers;

[Authorize]
public class TransactionsController : Controller
{
    private readonly DbBankContext _context;

    public TransactionsController(DbBankContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var document = User.FindFirstValue("Document");

        var transactions = await _context.Transactions
        .Include(t => t.FromAccountNavigation)
            .ThenInclude(a => a.UserNavigation)
        .Include(t => t.ToAccountNavigation)
            .ThenInclude(a => a.UserNavigation)
        .Where(t => t.FromAccountNavigation.UserNavigation.Document == document ||
                    t.ToAccountNavigation.UserNavigation.Document == document)
        .ToListAsync();

        var publicTransactions = new List<PublicTransactionDTO>();

        foreach (var t in transactions)
        {
            var newPublicTransaction = new PublicTransactionDTO { 
                Amount = t.Amount,
                Description = t.Description,
                CreatedAt = t.CreatedAt
            };

            //if authenticated user is the FromAccount them the transaction type is debit else its credit
            newPublicTransaction.Nature = t.FromAccountNavigation.UserNavigation.Document == document
            ? TransactionType.Debit
            : TransactionType.Credit;

            publicTransactions.Add(newPublicTransaction);
        }

        return View(publicTransactions);
    }
}
