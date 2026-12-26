using System;

namespace GestaoSistemas
{
    class Program
    {
        static void Main(string[] args)
        {
            RegistroSessoes registro = new RegistroSessoes();

            // Usa o indexador numérico para armazenar o identificador sem expor o array interno.
            registro[0] = "sessao-web-01";

            // A busca por texto é restrita a leitura para evitar gravações acidentais durante a validação.
            Console.WriteLine($"[Sessão | Consulta] Sessão registrada: {registro["sessao-web-01"]}");
        }
    }
}