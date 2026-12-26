using System;

namespace GestaoSistemas
{
    public class GravadorLog
    {
        // Executa uma única vez antes do primeiro uso da classe e não aceita modificador de acesso.
        static GravadorLog()
        {
            Console.WriteLine("1. Configuração global de log inicializada.");
        }

        // Executa a cada nova instância criada.
        public GravadorLog()
        {
            Console.WriteLine("2. Nova instância de gravador de log criada.");
        }
    }
}