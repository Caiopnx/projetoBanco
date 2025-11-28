namespace ControleContas;

public class Agencia
{
    private List<Conta> contas = new();

    public void InserirConta(Conta conta)
    {
        contas.Add(conta);
    }

    public decimal CalcularTotal()
    {
        return contas.Sum(c => c.Saldo);
    }
}
