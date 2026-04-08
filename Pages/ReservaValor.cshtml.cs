using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    public class ReservaValorModel : PageModel
    {
        
        [BindProperty]
        public int QuantidadeParticipantes { get; set; }

        [BindProperty]
        public decimal PrecoPacote { get; set; }

        
        public decimal ValorTotal { get; set; }

        public string? MensagemErro { get; set; }

       
        public bool CalculoRealizado { get; set; }

        // Func com expressão lambda
        private readonly Func<int, decimal, decimal> CalcularTotal = (quantidade, preco) => quantidade * preco;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            // Validação 
            if (QuantidadeParticipantes <= 0)
            {
                MensagemErro = "A quantidade de participantes deve ser maior que zero.";
                CalculoRealizado = false;
                return;
            }

        
            if (PrecoPacote <= 0)
            {
                MensagemErro = "O preço do pacote deve ser maior que zero.";
                CalculoRealizado = false;
                return;
            }

            // Cálculo do valor total usando o Func
            ValorTotal = CalcularTotal(QuantidadeParticipantes, PrecoPacote);

            MensagemErro = null;
            CalculoRealizado = true;
        }
    }
}