using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    public class CreatePacoteTuristicoModel : PageModel
    {
        [BindProperty]
        public PacoteTuristico NovoPacote { get; set; } = new PacoteTuristico();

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
            NovoPacote.Id = new Random().Next(1000, 9999);
            MensagemSucesso = $"Pacote cadastrado com sucesso! ID: {NovoPacote.Id}, Título: {NovoPacote.Titulo}.";
            MensagemErro = null;

            return Page();
        }
    }
}