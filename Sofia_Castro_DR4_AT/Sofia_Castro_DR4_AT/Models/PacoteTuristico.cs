using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sofia_Castro_DR4_AT.Models
{
    public class PacoteTuristico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório!!!")]
        [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "A data de início é obrigatória")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(PacoteTuristico), nameof(ValidarDataFutura))]
        public DateTime DataInicio { get; set; }

        public static ValidationResult ValidarDataFutura(DateTime data, ValidationContext context)
        {
            return data.Date >= DateTime.Today
                ? ValidationResult.Success
                : new ValidationResult("A data do pacote deve ser hoje ou futura!!!");
        }


        [Required]
        [Range(1, 100, ErrorMessage = "A capacidade  deve ser positiva!")]
        public int CapacidadeMaxima { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = " O preço deve ser maior que zero")]
        public decimal Preco { get; set; }


        public List<Destino> Destinos { get; set; } = new();

        [NotMapped]
        public List<int> DestinoIds { get; set; } = new();
    }
}
