using System;

namespace GestaoAtivos
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Equipamento equipamento = new Equipamento("SERIE-9988");
            Console.WriteLine($"Número de série: {equipamento.NumeroSerie} | Versão: {Equipamento.CodigoVersao}");

            // Mantido comentado para o projeto compilar:
            // readonly só aceita atribuição na declaração ou no construtor; const é fixo em compilação.
            // equipamento.NumeroSerie = "SERIE-ALTERADA";
            // Equipamento.CodigoVersao = "SK-V2";
        }
    }
}