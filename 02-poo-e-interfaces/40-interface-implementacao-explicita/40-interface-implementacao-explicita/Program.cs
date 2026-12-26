namespace GestaoSistemas
{
    class Program
    {
        static void Main(string[] args)
        {
            ControladorFila controlador = new ControladorFila();

            // Membros explícitos só ficam acessíveis pela referência do contrato correspondente.
            IProcessamentoFila processamento = controlador;
            processamento.Executar();

            IDescarteFila descarte = controlador;
            descarte.Executar();
        }
    }
}