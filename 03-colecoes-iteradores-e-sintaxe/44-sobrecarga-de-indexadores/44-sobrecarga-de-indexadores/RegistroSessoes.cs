namespace GestaoSistemas
{
    public class RegistroSessoes
    {
        private readonly string[] sessoes = new string[3];

        // Sobrecarga numérica para ler ou gravar uma sessão diretamente pela posição.
        public string this[int indice]
        {
            get { return sessoes[indice]; }
            set { sessoes[indice] = value; }
        }

        // Indexador somente leitura para validar se a sessão existe sem permitir alteração pela consulta.
        public bool this[string idSessao]
        {
            get
            {
                foreach (string item in sessoes)
                {
                    if (item == idSessao)
                    {
                        return true;
                    }
                }
                return false;
            }
        }
    }
}