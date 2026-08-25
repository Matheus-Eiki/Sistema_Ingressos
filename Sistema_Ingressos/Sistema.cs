using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace Sistema_Ingressos
{
    class Sistema
    {
        public string NomeCliente { get; set; } = string.Empty;
        public int QuantidadeIngresso { get; set; }
        public string CupomDesconto { get; set; }
        public int Idade { get; set; }

        public double CalcularCustoBruto()
        {
            double Taxa = 5.0;
            double Ingresso = 25.0;
            return Taxa + Ingresso;
            
        }

        public double CalcularDesconto()
        {
            double Desconto = 0.1;
            if (CupomDesconto == "CINEMA10")
            {
                return CalcularCustoBruto() - (CalcularCustoBruto() * Desconto);
            }
            else
            {
                return CalcularCustoBruto();
            }
            
        }
        public bool ElegivelNoturno()
        {
            if (QuantidadeIngresso > 1 && Idade >= 18)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
