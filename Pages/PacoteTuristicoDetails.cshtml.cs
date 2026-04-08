using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    public class PacoteTuristicoDetailsModel : PageModel
    {
        public PacoteTuristico? Pacote { get; set; }

        public string? MensagemErro { get; set; }

        // Lista simulada de pacotes (sem BD)
        private static readonly List<PacoteTuristico> PacotesSimulados = new()
        {
            new PacoteTuristico { Id = 1, Titulo = "Pacote Fortaleza 2026", Preco = 1500.00m, CapacidadeMaxima = 10, ReservasAtuais = 3 },
            new PacoteTuristico { Id = 2, Titulo = "Pacote Rio de Janeiro", Preco = 1200.00m, CapacidadeMaxima = 15, ReservasAtuais = 12 },
            new PacoteTuristico { Id = 3, Titulo = "Pacote Amazônia", Preco = 2500.00m, CapacidadeMaxima = 8, ReservasAtuais = 8 }
        };

        public void OnGet(int id)
        {
            Pacote = PacotesSimulados.FirstOrDefault(p => p.Id == id);

            if (Pacote == null)
            {
                MensagemErro = $"Pacote com ID {id} não encontrado.";
            }
        }
    }
}