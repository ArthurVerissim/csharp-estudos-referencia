using System;

namespace GestaoSistemas
{
    // Selada para impedir extensões que alterem a regra de persistência em arquivo.
    public sealed class GravadorLogArquivo : GravadorLogAuditoria
    {
        // Implementa a gravação exigida pela classe intermediária, substituindo o padrão de GravadorLog.
        public override void Gravar()
        {
            Console.WriteLine("[Log | Arquivo] Gravação de auditoria em arquivo executada.");
        }
    }
}