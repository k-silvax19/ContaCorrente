using System.Collections;
using System.Data.Common;
using System.Security.Cryptography;

string? pessoa2 = "Pessoa2";
decimal saldo2 = 3000;

int id = RandomNumberGenerator.GetInt32(1, 500);
string? pessoa = "Kauan S.";
decimal saldo = 1200;
decimal LimiteDisponivel = 1500;

Console.WriteLine("=====================");
Console.WriteLine($"Conta Corrente {id} de {pessoa}");
Console.WriteLine("=====================");
Console.WriteLine("[1] - Saque");
Console.WriteLine("[2] - Deposito");
Console.WriteLine("[3] - Consulta de saldo");
Console.WriteLine("[S] - Saiar");

Console.WriteLine(" ");

Console.Write("Digite uma opção: ");
string? opcaoSelecionada = Console.ReadLine()?.ToUpper();

if (opcaoSelecionada == "S")
{
    return;
}

switch (opcaoSelecionada)
{
    case "1":
        Console.Write("Digite um valor para Sacar: ");
        decimal valor = Convert.ToDecimal(Console.ReadLine());

        saldo = -valor;

        Console.WriteLine($"Voce tinha: {saldo}, Voce Sacou: {valor}");
        return;
    case "2":
        Console.Write("Digite um valor para depositar: ");
        decimal depositar = Convert.ToDecimal(Console.ReadLine());

        depositar -= saldo;
        depositar += saldo2;

        Console.WriteLine($"Voce Depositou para o {pessoa2} o valor de {depositar}.");

        return;
    case "3":
        Console.WriteLine($"O seu Saldo é {saldo}, seu limite é {LimiteDisponivel}");

        return;
    default:
        Console.WriteLine("Digite algo valido, tente novamente");
        return;
}