using System;

namespace GestaoEnergia
{
    public class ModuloBateria
    {
        // Aceita atribuição apenas na inicialização do objeto.
        public string CodigoFabricacao { get; init; }
        private int _nivelCarga;

        public bool EstaCritico
        {
            get
            {
                if (NivelCarga < 20)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        // Mantém a carga no intervalo válido de 0% a 100%.
        public int NivelCarga
        {
            get
            {
                return _nivelCarga;
            }
            set
            {
                if (value > 100)
                {
                    Console.WriteLine("Limite máximo atingido: carga ajustada para 100%.");
                    _nivelCarga = 100;
                }
                else if (value < 0)
                {
                    Console.WriteLine("Valor inválido: carga ajustada para 0%.");
                    _nivelCarga = 0;
                }
                else
                {
                    _nivelCarga = value;
                }
            }
        }
    }
}