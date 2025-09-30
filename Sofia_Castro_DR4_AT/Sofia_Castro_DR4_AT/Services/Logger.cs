
namespace Sofia_Castro_DR4_AT.Services
{

    public class Logger //exercicio 2 parte 1
    {
        private static List<string> ListaReservaLog = new List<string>();

        public static void LogToConsole(string mensagem) //Console
        {
            Console.WriteLine(mensagem);
        }

        public static void LogToFile(string mensagem)// arquivos
        {
            string pasta = "/wwwroot/file";
            Directory.CreateDirectory(pasta);
            string caminho = Path.Combine(pasta, "Reservas.txt");
            File.AppendAllText(caminho, $"{mensagem}{Environment.NewLine}");
        }

        public static void LogToMemory(string mensagem)//memória
        {
            ListaReservaLog.Add(mensagem);

        }

        public static List<string> obterLogsMemoria()
        { 
            return ListaReservaLog; 
        
        }
    }
}
