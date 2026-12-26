namespace GestaoSistemas
{
    public interface IDescarteFila
    {
        // Contrato dedicado à remoção de itens expirados ou inválidos da fila.
        void Executar();
    }
}