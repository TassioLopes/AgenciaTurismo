using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Clientes
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public EditModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Cliente Cliente { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Cliente = await _context.Clientes.FirstOrDefaultAsync(m => m.Id == id);
            if (Cliente == null) return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            try
            {
                _context.Update(Cliente);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cliente atualizado com sucesso!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClienteExists(Cliente.Id)) return NotFound();
                throw;
            }

            return RedirectToPage("./Index");
        }

        private bool ClienteExists(int id) => _context.Clientes.Any(e => e.Id == id);
    }
}