using System;

namespace GestaoEnergia
{
    public class Program
    {
        public static void Main(string[] args)
        {
            ModuloBateria modulo = new ModuloBateria() { CodigoFabricacao = "MOD-001", NivelCarga = 15 };
            Console.WriteLine($"Código: {modulo.CodigoFabricacao} | Carga: {modulo.NivelCarga}% | Crítico: {modulo.EstaCritico}");

            // Testa a trava de limite superior definida no setter.
            modulo.NivelCarga = 500;
            Console.WriteLine($"Código: {modulo.CodigoFabricacao} | Carga: {modulo.NivelCarga}% | Crítico: {modulo.EstaCritico}");

            // Mantido comentado para o projeto compilar:
            // propriedades init não aceitam alteração após a inicialização do objeto.
            // modulo.CodigoFabricacao = "MOD-ALTERADO";
            // Console.WriteLine($"Código: {modulo.CodigoFabricacao} | Carga: {modulo.NivelCarga}% | Crítico: {modulo.EstaCritico}");
        }
    }
}