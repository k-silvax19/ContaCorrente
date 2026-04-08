class EscreverMenu()
{
    public string? Menu(Banco primeiraConta)
    {
        Console.WriteLine("=====================");
        Console.WriteLine($"Conta Corrente de {primeiraConta.titular}");
        Console.WriteLine("=====================");
        Console.WriteLine("[1] - Saque");
        Console.WriteLine("[2] - Deposito");
        Console.WriteLine("[3] - Tranferencia");
        Console.WriteLine("[4] - Consulta de saldo");
        Console.WriteLine("[S] - Sair");

        Console.WriteLine(" ");

        Console.Write("Digite uma opção: ");
        string? opcaoSelecionada = Console.ReadLine()?.ToUpper();

        return opcaoSelecionada;
    }

    public void FazerSaque(Banco contaAcessada)
    {
        Console.Write("Digite um valor para Sacar: ");
        decimal valor = Convert.ToDecimal(Console.ReadLine());

        bool deuBoaSaque = contaAcessada.Saque(valor);

        if (!deuBoaSaque)
        {
            Console.WriteLine($"Voce não conseguiu sacar!");
            Console.WriteLine("APERTE QUALQUER TECLA PARA VOLTAR");

            Console.ReadKey();
        }
        else
            Console.WriteLine($"Voce Sacou o Valor de: {valor} ");
        Console.WriteLine("APERTE QUALQUER TECLA PARA VOLTAR");

        Console.ReadKey();
    }

    public void FazerDeposito(Banco contaAcessada)
    {
        Console.Write("Digite um valor para depositar: ");
        contaAcessada.deposito = Convert.ToDecimal(Console.ReadLine());

        contaAcessada.Deposito(contaAcessada.valor);

        Console.WriteLine($"O Valor Depositado foi: {contaAcessada.deposito}");
        Console.WriteLine("APERTE QUALQUER TECLA PARA VOLTAR");

        Console.ReadKey();
    }

    public void Transfer(Banco contaAcessada, Banco contaSecundariaTranferir)
    {
        Console.Write("Digite um valor para transferir: ");
        contaAcessada.transfer = Convert.ToDecimal(Console.ReadLine());

        bool deuBoaDeposito = contaAcessada.TranferirPara(contaSecundariaTranferir, contaAcessada.transfer);

        if (!deuBoaDeposito)
        {
            Console.WriteLine($"Voce não conseguiu transferir!");
            Console.WriteLine("APERTE QUALQUER TECLA PARA VOLTAR");

            Console.ReadKey();
        }
        else
            Console.WriteLine($"o valor de: {contaAcessada.transfer} trasferido com sucesso!");
        Console.WriteLine("APERTE QUALQUER TECLA PARA VOLTAR");

        Console.ReadKey();
    }
}
