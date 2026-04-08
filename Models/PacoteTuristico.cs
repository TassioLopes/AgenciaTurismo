using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models
{
    public class PacoteTuristico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório.")]
        [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O preço é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Preco { get; set; }

        [Required(ErrorMessage = "A capacidade máxima é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "A capacidade deve ser maior que zero.")]
        public int CapacidadeMaxima { get; set; }

        public int ReservasAtuais { get; set; }

        // Navegação 1-* Reserva
        public List<Reserva> Reservas { get; set; } = new();

        // Navegação muitos-para-muitos com CidadeDestino
        public List<PacoteTuristicoCidade> PacotesTuristicosCidades { get; set; } = new();
    }
}