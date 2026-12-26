using System;

namespace GestaoSistemas
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] prioridadesRequisicao = { "Baixa", "Normal", "Média", "Alta", "Crítica" };

            // Usa ^1 para acessar o último nível sem depender do cálculo de Length - 1.
            Console.WriteLine($"[Requisição | Topo] Maior prioridade: {prioridadesRequisicao[^1]}");

            // Seleciona da prioridade média até o topo da escala.
            string[] prioridadesSuperiores = prioridadesRequisicao[2..];

            foreach (string prioridade in prioridadesSuperiores)
            {
                Console.WriteLine($"[Requisição | Escalonamento] Prioridade: {prioridade}");
            }

            // Evita NullReferenceException quando não há requisições extras inicializadas.
            string[] requisicoesExtras = null;
            Console.WriteLine($"[Requisição | Extras] Quantidade: {requisicoesExtras?.Length}");
        }
    }
}