namespace GestaoSistemas
{
    // Remove a implementação genérica e obriga cada subclasse a definir a própria gravação.
    public abstract class GravadorLogAuditoria : GravadorLog
    {
        public abstract override void Gravar();
    }
}