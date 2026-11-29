using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_akushevich.Data;
using wt_lab12_12auth_validation_akushevich.Models;

namespace wt_lab12_12auth_validation_akushevich.Pages.Accounts;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<BankAccount> Accounts { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.BankAccounts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var text = Search.Trim().ToLower();

            query = query.Where(a =>
                a.OwnerName.ToLower().Contains(text) ||
                a.AccountNumber.ToLower().Contains(text));
        }

        Accounts = await query
            .OrderBy(a => a.OwnerName)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var account = await _context.BankAccounts.FindAsync(id);

        if (account != null)
        {
            _context.BankAccounts.Remove(account);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage();
    }
}