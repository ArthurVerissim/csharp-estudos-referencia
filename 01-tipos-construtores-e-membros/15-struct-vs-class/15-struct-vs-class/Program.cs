using System;

namespace GestaoSistemas
{
    public class Program
    {
        public static void Main(string[] args)
        {
            PaginacaoReferencia referenciaOriginal = new PaginacaoReferencia();
            referenciaOriginal.Pagina = 10;
            referenciaOriginal.TamanhoPagina = 20;

            // Como class é tipo de referência, as duas variáveis apontam para o mesmo objeto.
            PaginacaoReferencia referenciaCopia = referenciaOriginal;
            referenciaCopia.Pagina = 999;

            Console.WriteLine($"Página original após alterar a cópia (class): {referenciaOriginal.Pagina}");

            PaginacaoValor valorOriginal = new PaginacaoValor();
            valorOriginal.Pagina = 10;
            valorOriginal.TamanhoPagina = 20;

            // Como struct é tipo de valor, a atribuição copia os dados para uma instância independente.
            PaginacaoValor valorCopia = valorOriginal;
            valorCopia.Pagina = 999;

            Console.WriteLine($"Página original após alterar a cópia (struct): {valorOriginal.Pagina}");
        }
    }
}