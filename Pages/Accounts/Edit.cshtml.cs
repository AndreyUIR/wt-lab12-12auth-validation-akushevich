using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab12_12auth_validation_akushevich.Data;
using wt_lab12_12auth_validation_akushevich.Models;

namespace wt_lab12_12auth_validation_akushevich.Pages.Accounts;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;

    public EditModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public BankAccount Account { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var account = await _context.BankAccounts.FindAsync(id.Value);

        if (account == null)
        {
            return NotFound();
        }

        Account = account;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var existing = await _context.BankAccounts.FindAsync(Account.Id);

        if (existing == null)
        {
            return NotFound();
        }

        // Меняем только разрешённые поля: баланс и номер из формы не берём
        existing.OwnerName = Account.OwnerName;
        existing.IsActive = Account.IsActive;
        existing.Description = Account.Description;

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}