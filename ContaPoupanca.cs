namespace ControleContas;

public class ContaPoupanca : Conta
{
    public ContaPoupanca(Cliente titular, long numero)
        : base(titular, numero) { }

    public override bool Sacar(decimal valor)
    {
        decimal taxa = 0.02m;
        decimal valorTotal = valor + taxa;

        if (Saldo >= valorTotal)
        {
            Saldo -= valorTotal;
            return true;
        }
        return false;
    }
}
