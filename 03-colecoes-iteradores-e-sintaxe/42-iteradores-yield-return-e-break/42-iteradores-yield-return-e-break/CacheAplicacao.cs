using System.Collections;

namespace GestaoSistemas
{
    // Permite iterar diretamente com foreach sem expor o array interno.
    public class CacheAplicacao : IEnumerable
    {
        private readonly string[] entradas = { "Perfil", "Preferências", "Registro inválido", "Permissões", "Atalhos" };

        public IEnumerator GetEnumerator()
        {
            // Entrega os itens sob demanda e interrompe a leitura antes de um registro inválido.
            for (int i = 0; i < entradas.Length; i++)
            {
                if (entradas[i] == "Registro inválido")
                {
                    yield break;
                }

                yield return entradas[i];
            }
        }
    }
}