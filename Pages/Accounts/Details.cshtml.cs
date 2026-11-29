using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab12_12auth_validation_akushevich.Data;
using wt_lab12_12auth_validation_akushevich.Models;

namespace wt_lab12_12auth_validation_akushevich.Pages.Accounts;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;

    public DetailsModel(AppDbContext context)
    {
        _context = context;
    }

    public BankAccount Account { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var account = await _context.BankAccounts.FindAsync(id);

        if (account == null)
        {
            return NotFound();
        }

        Account = account;
        return Page();
    }
}