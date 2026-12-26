namespace GestaoSistemas
{
    public interface IProcessamentoFila
    {
        // Contrato dedicado ao consumo regular de itens da fila.
        void Executar();
    }
}