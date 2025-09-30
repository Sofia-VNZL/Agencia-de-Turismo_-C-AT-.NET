namespace Sofia_Castro_DR4_AT.Services
{
    public delegate decimal CalculateDelegate(decimal precoOriginal);
    public class Desconto
    {
        public static decimal AplicarDesconto(decimal precoOriginal) //exercicio 1 de delegate
        {
            return precoOriginal * 0.9m; 
        }
    }
}
