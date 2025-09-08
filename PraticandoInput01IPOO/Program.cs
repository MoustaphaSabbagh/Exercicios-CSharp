// See https://aka.ms/new-console-template for more information
using PraticandoInput01IPOO;

Produto1 Compra = new Produto1();

//ENTRADA DE DADOS DO USUARIO
Console.Write("Digite o Nome do Produto:");
Compra.Celular = Console.ReadLine();

Console.Write("Digite o Valor do Produto:");
Compra.Valor = Double.Parse(Console.ReadLine());

Console.Write("Digite a Quantidade");
Compra.Quantidade = int.Parse(Console.ReadLine());

Compra.Total();

Compra.ImprimirDados();