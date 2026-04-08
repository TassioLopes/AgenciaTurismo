using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    public class CapacidadeReservaModel : PageModel
    {
        // Simulação de um pacote fixo 
        private static PacoteTuristico pacote = new PacoteTuristico
        {
            Id = 1,
            Titulo = "Pacote Fortaleza 2026",
            Preco = 1500.00m,
            CapacidadeMaxima = 3,
            ReservasAtuais = 0
        };

        [BindProperty]
        public string NomeCliente { get; set; } = string.Empty;

        public string? Mensagem { get; set; }

        public PacoteTuristico Pacote => pacote;

        public void OnGet()
        {
            // Associa o método de tratamento ao evento
            Reserva.CapacityReached -= RegistrarNoConsole;
            Reserva.CapacityReached += RegistrarNoConsole;
        }

        public void OnPost()
        {
            // Garante que o evento continue associado no post
            Reserva.CapacityReached -= RegistrarNoConsole;
            Reserva.CapacityReached += RegistrarNoConsole;

            if (string.IsNullOrWhiteSpace(NomeCliente))
            {
                Mensagem = "Informe o nome do cliente.";
                return;
            }

            bool reservaRealizada = Reserva.TentarReservar(pacote, NomeCliente);

            if (reservaRealizada)
            {
                Mensagem = $"Reserva realizada com sucesso para {NomeCliente}.";
            }
            else
            {
                Mensagem = "Não foi possível realizar a reserva porque a capacidade do pacote foi atingida.";
            }
        }

        // Método handler do evento
        private void RegistrarNoConsole(string mensagem)
        {
            Console.WriteLine($"[ALERTA DE CAPACIDADE] {mensagem}");
        }
    }
}