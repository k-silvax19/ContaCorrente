using System.ComponentModel;

class Banco()
{
    public string? titular;
    public decimal saldo;
    public decimal deposito;
    public decimal transfer;
    public decimal valor;
    public decimal limiteDisponivel;
    public bool Saque(decimal valor)
    {
        if (valor >= saldo + limiteDisponivel)
            return false;
        saldo -= valor;

        return true;
    }

    public void Deposito(decimal depositar)
    {
        saldo += deposito;
    }

    public bool TranferirPara(Banco contaSecundariaTranferir, decimal transfer)
    {
        bool deuBoaDeposito = this.Saque(transfer);

        if (!deuBoaDeposito)
            return false;
        contaSecundariaTranferir.Deposito(transfer);

        return true;
    }

    public void Consulta(decimal saldo)
    {
        Console.WriteLine($"O seu Saldo é {saldo}, seu limite é {limiteDisponivel}");
    }
}