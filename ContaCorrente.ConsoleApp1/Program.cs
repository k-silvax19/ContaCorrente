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
        primeiraConta.limiteDisponivel = 1800;

        Banco segundaConta = new Banco();
        segundaConta.titular = "Segunda Pessoa";
        segundaConta.saldo = 2000;
        segundaConta.limiteDisponivel = 2300;

        EscreverMenu menu = new EscreverMenu();
        Banco contaAcessada = primeiraConta;

        while (true)
        {
            string? opcaoSelecionada = menu.Menu(contaAcessada);

            if (opcaoSelecionada == "S")
            {
                return;
            }

            switch (opcaoSelecionada)
            {
                case "1":
                    menu.FazerSaque(contaAcessada);
                    break;
                case "2":
                    menu.FazerDeposito(contaAcessada);
                    break;
                case "3":
                    menu.Transfer(contaAcessada, segundaConta);
                    break;

                case "4":
                    primeiraConta.Consulta(primeiraConta.saldo);
                    break;

                default:
                    Console.WriteLine("Digite algo valido, tente novamente");
                    break;
            }
        }
    }
}