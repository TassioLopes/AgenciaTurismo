using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    public class CreateReservaModel : PageModel
    {
        [BindProperty]
        public Reserva NovaReserva { get; set; } = new Reserva();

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
            NovaReserva.Id = new Random().Next(1000, 9999);
            MensagemSucesso = $"Reserva cadastrada com sucesso! ID: {NovaReserva.Id}, Cliente: {NovaReserva.NomeCliente}.";
            MensagemErro = null;

            return Page();
        }
    }
}