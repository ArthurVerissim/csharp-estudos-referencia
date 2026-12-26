using System;

namespace GestaoServicos
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Um serviço recebe o limite explicitamente; o outro usa o padrão via construtor encadeado.
            ConfiguracaoServico servicoPersonalizado = new ConfiguracaoServico("API-Pagamentos", 25);
            ConfiguracaoServico servicoPadrao = new ConfiguracaoServico("API-Catalogo");

            Console.WriteLine($"Serviço: {servicoPersonalizado.Nome} | Limite de conexões: {servicoPersonalizado.LimiteConexoes}");
            Console.WriteLine($"Serviço: {servicoPadrao.Nome} | Limite de conexões: {servicoPadrao.LimiteConexoes}");
        }
    }
}