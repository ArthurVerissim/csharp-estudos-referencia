using System;

namespace GestaoSistemas
{
    public class Program
    {
        public static void Main(string[] args)
        {
            int tamanhoLote = 10;
            // O modificador ref permite que o método altere a variável local diretamente.
            AjustarTamanhoLote(ref tamanhoLote);
            Console.WriteLine($"Tamanho do lote após ajuste: {tamanhoLote}");

            // Usa tupla sem nomes para retornar mais de um valor sem criar uma classe dedicada.
            var resumoFila = ObterResumoFila();
            Console.WriteLine($"Fila: {resumoFila.Item1} | Itens pendentes: {resumoFila.Item2}");
        }

        static void AjustarTamanhoLote(ref int tamanho)
        {
            tamanho = 100;
        }

        static (string, int) ObterResumoFila()
        {
            return ("Fila-Notificacoes", 10);
        }
    }
}