using Microsoft.AspNetCore.Mvc.RazorPages;  // ← Essencial para PageModel

namespace AgenciaTurismo.Pages  // ← Namespace correto do projeto
{
    public class AccessDeniedModel : PageModel  // ← Herda de PageModel
    {
        public void OnGet()
        {
            // Página simples de acesso negado
        }
    }
}
