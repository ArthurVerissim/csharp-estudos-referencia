using System;

namespace GestaoSistemas
{
    public class RequisicaoConsulta : Requisicao
    {
        // Sobrescreve o método da base, mantendo o despacho polimórfico.
        public override void Processar()
        {
            Console.WriteLine("Processando requisição de consulta.");
        }
    }
}