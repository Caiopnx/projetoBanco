namespace ControleContas;

public class ContaCorrente : Conta
{
    public ContaCorrente(Cliente titular, long numero)
        : base(titular, numero) { }
}
