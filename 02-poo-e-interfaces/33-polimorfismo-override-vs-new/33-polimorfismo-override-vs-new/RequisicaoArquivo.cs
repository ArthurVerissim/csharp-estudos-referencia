using System;

namespace GestaoSistemas
{
    public class RequisicaoArquivo : Requisicao
    {
        // Oculta o método da base (new); só é chamado quando a referência é do tipo RequisicaoArquivo.
        public new void Processar()
        {
            Console.WriteLine("Processando requisição de arquivo.");
        }
    }
}