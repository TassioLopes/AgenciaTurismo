using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models
{
    public class PaisDestino
    {
        public int Id { get; set; }

        [Required]
        [MinLength(2)]
        public string Nome { get; set; } = string.Empty;

        // Navegação 1-* CidadeDestino
        public List<CidadeDestino> CidadesDestino { get; set; } = new();
    }
}