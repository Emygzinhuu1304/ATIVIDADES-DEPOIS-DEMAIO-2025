using Pratica_de_POO_2;

//PARTE DO CARTÃO
CartaoCredito Cartao = new CartaoCredito();
Cartao.numero = 017;

Console.WriteLine("Dados do Cartão: ");
Console.WriteLine("-----------------------------");
Console.WriteLine("Número do Cartão: " + Cartao.numero);
Console.WriteLine("-----------------------------");

//PARTE DO CLIENTE
Cliente clien = new Cliente();
clien.NomeCliente = "Miguel";
clien.cpf = "887.543.332-45";

Console.WriteLine("Dados do Cliente: ");
Console.WriteLine("-----------------------------");
Console.WriteLine("Nome do Cliente: " + clien.NomeCliente);
Console.WriteLine("-----------------------------");
Console.WriteLine("CPF do Cliente: " + clien.cpf);
Console.WriteLine("-----------------------------");
