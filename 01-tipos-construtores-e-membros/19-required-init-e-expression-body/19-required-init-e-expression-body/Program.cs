using System;

namespace GestaoSistemas
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Informa apenas o usuário obrigatório para validar o valor padrão de Situacao.
            SessaoUsuario sessao = new SessaoUsuario() { Usuario = "marina.costa" };
            Console.WriteLine($"Detalhes da sessão: {sessao.Descricao}");
        }
    }
}