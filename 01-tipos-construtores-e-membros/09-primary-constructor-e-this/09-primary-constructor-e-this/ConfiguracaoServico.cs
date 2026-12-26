namespace GestaoServicos
{
    public class ConfiguracaoServico(string nomeInicial, int limiteConexoesInicial)
    {
        public string Nome = nomeInicial;
        public int LimiteConexoes = limiteConexoesInicial;

        // Mantém 100 conexões simultâneas como padrão quando o limite não é informado.
        public ConfiguracaoServico(string nomeServico) : this(nomeServico, 100)
        {
        }
    }
}