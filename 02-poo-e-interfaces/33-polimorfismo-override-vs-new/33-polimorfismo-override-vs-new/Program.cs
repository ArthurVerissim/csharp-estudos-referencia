namespace GestaoSistemas
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // O array usa o tipo base: override roda a versão da subclasse, mas new mantém a da base.
            Requisicao[] requisicoes = { new RequisicaoConsulta(), new RequisicaoArquivo(), new Requisicao() };

            foreach (Requisicao requisicaoAtual in requisicoes)
            {
                requisicaoAtual.Processar();
            }
        }
    }
}