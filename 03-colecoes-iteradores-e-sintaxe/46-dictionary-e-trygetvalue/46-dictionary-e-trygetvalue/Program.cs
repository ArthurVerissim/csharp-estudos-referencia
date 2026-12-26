using System;
using System.Collections.Generic;

namespace GestaoSistemas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("[Lotes | Início] Controle de lotes inicializado.");
            Dictionary<string, int> registrosPorLote = new Dictionary<string, int>();

            // Add falha em chaves duplicadas; o indexador insere ou sobrescreve o valor existente.
            registrosPorLote.Add("lote-clientes", 100);
            registrosPorLote.Add("lote-pedidos", 80);
            registrosPorLote["lote-estoque"] = 50;
            registrosPorLote["lote-pedidos"] = 90;

            // Evita KeyNotFoundException ao consultar um lote que pode não existir no dicionário.
            if (registrosPorLote.TryGetValue("lote-fornecedores", out int totalRegistros))
            {
                Console.WriteLine($"[Lotes | Consulta] Registros em lote-fornecedores: {totalRegistros}");
            }
            else
            {
                Console.WriteLine("[Lotes | Consulta] lote-fornecedores não encontrado.");
            }

            // Remove a chave diretamente, sem deixar posição vazia na coleção.
            registrosPorLote.Remove("lote-estoque");

            foreach (var lote in registrosPorLote)
            {
                Console.WriteLine($"[Lotes | Listagem] {lote.Key} | {lote.Value}");
            }
        }
    }
}
