class Banco()
{
    public string? titular;

    public decimal saldo;

    public decimal LimiteDisponivel;

    public void Saque()
    {
        Console.Write("Digite um valor para Sacar: ");
        decimal valor = Convert.ToDecimal(Console.ReadLine());

        saldo = -valor;

        Console.WriteLine($"Voce Sacou: {valor}");
        return;
    }

    public void TranferirPara(Banco contaSecundariaTranferir)
    {
        Console.Write("Digite um valor para depositar: ");
        decimal depositar = Convert.ToDecimal(Console.ReadLine());

        saldo -= depositar;
        contaSecundariaTranferir.saldo += depositar;

        Console.WriteLine($"o valor de: {depositar} foi depositado com sucesso!");
    }

    public void Consulta()
    {
        Console.WriteLine($"O seu Saldo é {saldo}, seu limite é {LimiteDisponivel}");
    }

}
