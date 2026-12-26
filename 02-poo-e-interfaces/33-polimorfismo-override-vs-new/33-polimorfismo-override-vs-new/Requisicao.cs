using System;

namespace GestaoSistemas
{
    public class Requisicao
    {
        // Define o comportamento padrão que pode ser sobrescrito pelas subclasses.
        public virtual void Processar()
        {
            Console.WriteLine("Processando requisição padrão.");
        }
    }
}