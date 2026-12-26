using System;

namespace GestaoSistemas
{
    public class ControladorFila : IDescarteFila, IProcessamentoFila
    {
        // Implementação explícita evita colisão entre os dois contratos com o método Executar.
        void IDescarteFila.Executar()
        {
            Console.WriteLine("[Fila | Descarte] Itens expirados removidos da fila.");
        }

        void IProcessamentoFila.Executar()
        {
            Console.WriteLine("[Fila | Processamento] Itens pendentes processados.");
        }
    }
}