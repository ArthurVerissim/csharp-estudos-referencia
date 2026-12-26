using System;

namespace GestaoSistemas
{
    public class GravadorLog
    {
        // Comportamento padrão opcional para subclasses que não exigem gravação dedicada.
        public virtual void Gravar()
        {
            Console.WriteLine("[Log | Padrão] Gravação genérica executada.");
        }
    }
}