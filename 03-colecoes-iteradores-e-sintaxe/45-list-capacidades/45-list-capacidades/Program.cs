using System;
using System.Collections.Generic;

namespace GestaoSistemas
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> conexoesAtivas = new List<string>();
            conexoesAtivas.Add("conexao-01");
            conexoesAtivas.Add("conexao-02");
            conexoesAtivas.Add("conexao-03");
            conexoesAtivas.Add("conexao-04");
            conexoesAtivas.Add("conexao-05");

            // A capacidade dobra para 8 ao exceder 4 itens, evitando realocações a cada adição.
            Console.WriteLine($"[Conexões | Alocação] Itens: {conexoesAtivas.Count} | Capacidade: {conexoesAtivas.Capacity}");

            // Insere na posição 3 aproveitando a folga já alocada.
            conexoesAtivas.Insert(3, "conexao-dedicada");

            if (conexoesAtivas.Contains("conexao-externa"))
            {
                Console.WriteLine("[Conexões | Verificação] Conexão externa encontrada na lista.");
            }

            // Remove as duas primeiras posições; os itens seguintes recuam e a capacidade alocada é mantida.
            conexoesAtivas.RemoveAt(0);
            conexoesAtivas.RemoveAt(0);

            Console.WriteLine($"[Conexões | Após remoção] Itens: {conexoesAtivas.Count} | Capacidade: {conexoesAtivas.Capacity}");

            // Libera a folga de memória após a queda de uso (4 de 8 posições).
            conexoesAtivas.TrimExcess();

            Console.WriteLine($"[Conexões | Pós-ajuste] Itens: {conexoesAtivas.Count} | Capacidade: {conexoesAtivas.Capacity}");
        }
    }
}