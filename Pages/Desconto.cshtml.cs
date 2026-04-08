using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    public class DescontoModel : PageModel
    {
        // Delegate personalizado
        public delegate decimal CalculateDelegate(decimal preco);

        [BindProperty]
        public decimal PrecoInformado { get; set; }

        public decimal PrecoCalculado { get; set; }

        public bool CalculoRealizado { get; set; }

        public string? MensagemErro { get; set; }

        public string PrecoOriginalFormatado => $"R$ {PrecoInformado:F2}";
        public string PrecoComDescontoFormatado => $"R$ {PrecoCalculado:F2}";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (PrecoInformado <= 0)
            {
                MensagemErro = "Informe um valor maior que zero.";
                CalculoRealizado = false;
                return;
            }

            CalculateDelegate calcularDesconto = AplicarDescontoDezPorCento;

            PrecoCalculado = calcularDesconto(PrecoInformado);
            CalculoRealizado = true;
            MensagemErro = null;
        }

        private decimal AplicarDescontoDezPorCento(decimal preco)
        {
            return preco - (preco * 0.10m);
        }
    }
}