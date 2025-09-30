using System.Data;
using Microsoft.EntityFrameworkCore;
using Sofia_Castro_DR4_AT.Models;

namespace Sofia_Castro_DR4_AT.Data
{
    public class AgenciaTurismoContext : DbContext
    {
        public AgenciaTurismoContext(DbContextOptions<AgenciaTurismoContext> options)
            : base(options)
        {
        }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Destino> Destinos { get; set; }
        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }



        //para ter algo no banco...
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Cliente>().HasData(
                new Cliente { Id = 1, Nome = "Ana Souza", Email = "ana@email.com" },
                new Cliente { Id = 2, Nome = "Carlos Lima", Email = "carlos@email.com" }
            );

            
            modelBuilder.Entity<Destino>().HasData(
                new Destino { Id = 1, Nome = "Gramado", Pais = "Brasil" },
                new Destino { Id = 2, Nome = "Margarita", Pais = "Venezuela" }
            );

            
            modelBuilder.Entity<PacoteTuristico>().HasData(
                new PacoteTuristico
                {
                    Id = 1,
                    Titulo = "Férias na Serra",
                    DataInicio = new DateTime(2026, 2, 20),
                    CapacidadeMaxima = 5,
                    Preco = 1899.90m
                }
            );

            
            modelBuilder.Entity<Reserva>().HasData(
                new Reserva
                {
                    Id = 1,
                    ClienteId = 1,
                    PacoteTuristicoId = 1,
                    DataReserva = new DateTime(2026, 3, 20)
                }
            );
        }


    }

}  

