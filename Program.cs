namespace ControleContas;

class Program
{
    static void Main()
    {
        Cliente cli = new Cliente("Caio", 1998, "12345678901", "email@mail.com");

        ContaCorrente cc = new ContaCorrente(cli, 2000);
        cc.Depositar(100);

        ContaEspecial ce = new ContaEspecial(cli, 2001, 500);

        Agencia agencia = new Agencia();
        agencia.InserirConta(cc);
        agencia.InserirConta(ce);

        Console.WriteLine($"Total da agência: {agencia.CalcularTotal()}");
    }
}
