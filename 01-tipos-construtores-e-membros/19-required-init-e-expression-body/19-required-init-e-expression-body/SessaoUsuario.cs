namespace GestaoSistemas
{
    public class SessaoUsuario
    {
        // Assume "Inativa" quando a sessão é criada sem situação explícita.
        public string Situacao { get; set; } = "Inativa";

        // Obrigatório na criação do objeto e imutável após a inicialização.
        public required string Usuario { get; init; }

        // Calcula o texto na leitura para refletir sempre os valores atuais.
        public string Descricao => $"Usuário: {Usuario} | Situação: {Situacao}";
    }
}