using System.Collections;
using System.Data.Common;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
class Inicio()
{
    static void Main(string[] args)
    {
        Banco primeiraConta = new Banco();
        primeiraConta.titular = "Kauan S.";
        primeiraConta.saldo = 1500;
        primeiraConta.LimiteDisponivel = 1800;

        Banco segundaConta = new Banco();
        segundaConta.titular = "Segunda Pessoa";
        segundaConta.saldo = 2000;
        segundaConta.LimiteDisponivel = 2300;


        Console.WriteLine("=====================");
        Console.WriteLine($"Conta Corrente de {primeiraConta.titular}");
        Console.WriteLine("=====================");
        Console.WriteLine("[1] - Saque");
        Console.WriteLine("[2] - Deposito");
        Console.WriteLine("[3] - Consulta de saldo");
        Console.WriteLine("[S] - Sair");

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
                primeiraConta.Saque();
                return;

            case "2":
                primeiraConta.TranferirPara(segundaConta);
                return;
            case "3":
                primeiraConta.Consulta();
                return;
            default:
                Console.WriteLine("Digite algo valido, tente novamente");
                return;
        }
    }
}