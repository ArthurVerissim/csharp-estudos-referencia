namespace GestaoAtivos
{
    public class Equipamento
    {
        // Compartilhado por toda a classe e fixo em compilação.
        public const string CodigoVersao = "SK-V1";

        // Definido apenas na instanciação; cada equipamento mantém o próprio número.
        public readonly string NumeroSerie;

        public Equipamento(string numeroSerie)
        {
            NumeroSerie = numeroSerie;
        }
    }
}