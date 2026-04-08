using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models
{
    public class CidadeDestino
    {
        public int Id { get; set; }

        [Required]
        [MinLength(2)]
        public string Nome { get; set; } = string.Empty;

        // FK e navegação para PaisDestino (1-*)
        public int PaisDestinoId { get; set; }
        public PaisDestino? PaisDestino { get; set; }

        // Navegação muitos-para-muitos com PacoteTuristico
        public List<PacoteTuristicoCidade> PacotesTuristicosCidades { get; set; } = new();
    }
}