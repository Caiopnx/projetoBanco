namespace ControleContas;

public abstract class Conta
{
    public long Numero { get; protected set; }
    public decimal Saldo { get; protected set; }
    public Cliente Titular { get; private set; }

    public Conta(Cliente titular, long numero)
    {
        if (numero <= 999)
            throw new Exception("Número da conta deve ser superior a 999.");

        Titular = titular;
        Numero = numero;
        Saldo = 10m;
    }

    public Conta(Cliente titular, decimal saldoInicial, long numero)
        : this(titular, numero)
    {
        Saldo = saldoInicial;
    }

    public virtual bool Sacar(decimal valor)
    {
        decimal taxa = 0.10m;
        decimal valorTotal = valor + taxa;

        if (Saldo >= valorTotal)
        {
            Saldo -= valorTotal;
            return true;
        }
        return false;
    }

    public void Depositar(decimal valor)
    {
        if (valor <= 0)
            throw new Exception("Valor inválido");
        Saldo += valor;
    }

    public bool Transferir(Conta destino, decimal valor)
    {
        if (this.Sacar(valor))
        {
            destino.Depositar(valor);
            return true;
        }
        return false;
    }
}
