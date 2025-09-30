using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Sofia_Castro_DR4_AT.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        //separando a navgação :
        [ValidateNever]
        public Cliente Cliente { get; set; }


        [ValidateNever]
        public PacoteTuristico PacoteTuristico { get; set; }

        //...

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "O ID do cliente deve ser positivo")]
        [Display(Name = "Cliente")]

        public int ClienteId { get; set; }


        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "O ID do pacote deve ser positivo")]
        [Display(Name = "Pacote Turístico")]
        public int PacoteTuristicoId { get; set; }


        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Data da Reserva")]
        [CustomValidation(typeof(Reserva), nameof(ValidarDataFutura))]
        public DateTime DataReserva { get; set; }

        public DateTime? DeletedAt { get; set; }

        public static ValidationResult ValidarDataFutura(DateTime data, ValidationContext context)
        {
            return data.Date >= DateTime.Today
                ? ValidationResult.Success
                : new ValidationResult("A data da reserva deve ser hoje ou futura!!!");
        }

        public List<Reserva> Reservas { get; set; } = new();

        //exercicio 4
        public event Action<string> CapacityReached;

        public void VerificarCapacidade(int reservasAtuais)
        {
            if (reservasAtuais >= PacoteTuristico.CapacidadeMaxima)
            {
                CapacityReached?.Invoke($"Capacidade máxima atingida para o pacote '{PacoteTuristico.Titulo}'!");
            }
        }

        
        

    }
}
