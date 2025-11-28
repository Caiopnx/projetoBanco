namespace ControleContas;

public class ContaEspecial : Conta
{
    public decimal Limite { get; private set; }

    public ContaEspecial(Cliente titular, long numero, decimal limite)
        : base(titular, numero)
    {
        Limite = limite;
    }

    public override bool Sacar(decimal valor)
    {
        decimal taxa = 0.05m;
        decimal valorTotal = valor + taxa;

        if (Saldo + Limite >= valorTotal)
        {
            Saldo -= valorTotal;
            return true;
        }
        return false;
    }
}
