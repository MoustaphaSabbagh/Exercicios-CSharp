using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PraticandoInput01IPOO
{

    //CLASSE PRODUTO
    public class Produto1
    {
        public string Celular { get; set; }
        public double Valor { get; set; }
        public int Quantidade { get; set; }
        public double ValorTotal { get; set; }
    
        //SAIDA DE DADOS
    public void ImprimirDados()
        {
            Console.WriteLine("========= COMPRA =========");
            Console.WriteLine($"Produto:{Celular}");
            Console.WriteLine($"Valor:{Valor}");
            Console.WriteLine($"Quantidade:{Quantidade}");
            Console.WriteLine($"Valor Total a pagar:{ValorTotal}");
            Console.WriteLine("==========================");
        }

        //PROCESSAMENTO
        public double Total()
        {
            ValorTotal = Valor * Quantidade;
            return ValorTotal;
        }

    }
}