namespace ControleContas;

public class Cliente
{
    public string Email { get; private set; }
    public int AnoNascimento { get; private set; }
    public string Nome { get; private set; }
    public string Cpf { get; private set; }

    public Cliente(string nome, int ano, string cpf, string email)
    {
        if (cpf == null || cpf.Length != 11)
            throw new Exception("CPF deve ter 11 dígitos.");

        int idade = DateTime.Now.Year - ano;
        if (idade < 18)
            throw new Exception("Cliente deve ser maior de 18 anos.");

        Nome = nome;
        AnoNascimento = ano;
        Cpf = cpf;
        Email = email;
    }
}
