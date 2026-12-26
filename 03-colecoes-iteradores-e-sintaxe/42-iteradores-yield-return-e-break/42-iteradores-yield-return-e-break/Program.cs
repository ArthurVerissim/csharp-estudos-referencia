using System;

namespace GestaoSistemas
{
    class Program
    {
        static void Main(string[] args)
        {
            CacheAplicacao cache = new CacheAplicacao();

            // Consome as entradas válidas sob demanda até o critério de parada do iterador.
            foreach (string entrada in cache)
            {
                Console.WriteLine($"[Cache | Leitura] Entrada: {entrada}");
            }
        }
    }
}