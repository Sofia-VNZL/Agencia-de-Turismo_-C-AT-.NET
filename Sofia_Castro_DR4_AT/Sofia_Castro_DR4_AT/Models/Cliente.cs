using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sofia_Castro_DR4_AT.Models
{
    public class Cliente
    {
        public int Id { get; set; }


        [Required]
        [StringLength(100)]
        public string Nome { get; set; }


        [Required]
        [StringLength(100)]
        public string Email { get; set; }

        //
        public List <Reserva> Reservas { get; set; }
    }
}
