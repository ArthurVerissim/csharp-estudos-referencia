namespace GestaoSistemas
{
    class Program
    {
        static void Main(string[] args)
        {
            // Garante a execução da gravação dedicada em vez do comportamento padrão.
            GravadorLogArquivo gravadorArquivo = new GravadorLogArquivo();
            gravadorArquivo.Gravar();
        }
    }
}