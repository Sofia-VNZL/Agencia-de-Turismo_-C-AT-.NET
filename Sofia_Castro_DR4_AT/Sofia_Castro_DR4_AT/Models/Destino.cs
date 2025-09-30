using System.ComponentModel.DataAnnotations;

namespace Sofia_Castro_DR4_AT.Models
{
    public class Destino
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O nome do destino é obrigatório")]
        [MinLength(3, ErrorMessage = "O nome do destino deve ter pelo menos 3 caracteres!!!")]
        public string Nome { get; set; }


        [Required(ErrorMessage = "O país é obrigatório!!!")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "O nome do país deve ter entre 3 e 50 caracteres!!!")]
        public string Pais { get; set; }

        public List<PacoteTuristico> PacotesTuristicos { get; set; } = new();

    }
}
