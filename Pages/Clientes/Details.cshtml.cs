using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Clientes
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public DetailsModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        public Cliente? Cliente { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Cliente = await _context.Clientes
                .Include(c => c.Reservas)
                .IgnoreQueryFilters()  // ← Para deletados
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (Cliente == null) return NotFound();
            return Page();
        }
    }
}