using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    public class CreateClienteModel : PageModel
    {
        [BindProperty]
        public Cliente NovoCliente { get; set; } = new Cliente();

        public string? MensagemSucesso { get; set; }
        public string? MensagemErro { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                MensagemErro = "Corrija os erros no formulário.";
                return Page();
            }

            // Simulação de cadastro (sem BD)
            NovoCliente.Id = new Random().Next(1000, 9999);
            MensagemSucesso = $"Cliente cadastrado com sucesso! ID: {NovoCliente.Id}, Nome: {NovoCliente.Nome}, Email: {NovoCliente.Email}.";
            MensagemErro = null;

            return Page();
        }
    }
}
