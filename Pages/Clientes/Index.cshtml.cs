using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgenciaTurismo.Pages.Clientes
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public IndexModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        public List<Cliente> Clientes { get; set; } = new();

        public bool ShowDeleted { get; set; }

        public async Task OnGetAsync(bool? showDeleted = false)
        {
            ShowDeleted = showDeleted ?? false;

            var query = _context.Clientes
                .Include(c => c.Reservas)
                .AsNoTracking();

            if (!ShowDeleted)
            {
                query = query.Where(c => c.DeletedAt == null);  // Filtro padrão (ativos)
            }
            else
            {
                query = query.IgnoreQueryFilters();  // Ignora filtro global para deletados
            }

            Clientes = await query.ToListAsync();
        }
    }
}