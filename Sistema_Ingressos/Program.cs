using Sistema_Ingressos;

Console.WriteLine("************ Sistema de Ingressos CineCidade ************");
Console.WriteLine("");

Sistema sistema = new Sistema();
Console.Write("Nome: ");
sistema.NomeCliente = Console.ReadLine();

Console.Write("Quantidade de Ingressos: ");
sistema.QuantidadeIngresso = int.Parse(Console.ReadLine());

Console.Write("Cupom de Desconto: ");
sistema.CupomDesconto = Console.ReadLine().ToUpper();

Console.Write("Idade: ");
sistema.Idade = int.Parse(Console.ReadLine());

Console.WriteLine("\n ---------Ingresso");
Console.WriteLine($"Nome do Cliente: {sistema.NomeCliente.ToUpper()}");
Console.WriteLine($"Valor Bruto: {sistema.CalcularCustoBruto()} e Valor Final: {sistema.CalcularDesconto()}");
Console.WriteLine($"Sessão Noturna: {sistema.ElegivelNoturno()}");
Console.ReadKey();