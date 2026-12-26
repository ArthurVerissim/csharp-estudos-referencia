namespace GestaoSistemas
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Apenas a primeira instanciação dispara o construtor estático; as demais acionam apenas o de instância.
            GravadorLog logAcesso = new GravadorLog();
            GravadorLog logPedidos = new GravadorLog();
            GravadorLog logErros = new GravadorLog();
        }
    }
}