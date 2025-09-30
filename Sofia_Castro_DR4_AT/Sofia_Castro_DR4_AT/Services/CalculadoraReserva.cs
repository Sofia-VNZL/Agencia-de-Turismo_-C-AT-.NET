namespace Sofia_Castro_DR4_AT.Services
{
    public class CalculadoraReserva
    {
        public static Func<int, int, decimal> CalcularTotal = (dias, precoDiario) =>
        {
            return dias * precoDiario;
        }; 
    }
}
