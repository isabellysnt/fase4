using System;


public class Banco
{
    public string Nome { get; set; }
    public string CodigoBACEN { get; set; }
}


public abstract class Cliente
{
    public string Nome { get; set; }
    public string Endereco { get; set; }
    public string Email { get; set; }

    public abstract void ExibirDocumento();
}


public class PessoaFisica : Cliente
{
    public string CPF { get; set; }

    public override void ExibirDocumento()
    {
        Console.WriteLine($"CPF: {CPF}");
    }
}


public class PessoaJuridica : Cliente
{
    public string CNPJ { get; set; }
    public string RazaoSocial { get; set; }

    public override void ExibirDocumento()
    {
        Console.WriteLine($"CNPJ: {CNPJ}");
    }
}


public class ContaBancaria
{
    public string Numero { get; set; }
    public Cliente Titular { get; set; }
    public Banco Banco { get; set; }
}


public abstract class Transacao
{
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
    public ContaBancaria Origem { get; set; }
    public ContaBancaria Destino { get; set; }
}


public class TransacaoPix : Transacao
{
    public string ChavePix { get; set; }
}


public class TransacaoTed : Transacao
{
    public string Finalidade { get; set; }
}


class Program
{
    static void Main(string[] args)
    {
       
        Banco banco = new Banco
        {
            Nome = "Banco Central",
            CodigoBACEN = "001"
        };

       
        PessoaFisica clientePF = new PessoaFisica
        {
            Nome = "Maria Silva",
            CPF = "123.456.789-00",
            Email = "maria@email.com"
        };

        
        ContaBancaria conta1 = new ContaBancaria
        {
            Numero = "0001",
            Titular = clientePF,
            Banco = banco
        };

        
        TransacaoPix pix = new TransacaoPix
        {
            Valor = 250.00m,
            Data = DateTime.Now,
            Origem = conta1,
            Destino = conta1,
            ChavePix = "email@email.com"
        };

        Console.WriteLine("=== DADOS DO CLIENTE ===");
        Console.WriteLine(clientePF.Nome);
        clientePF.ExibirDocumento();

        Console.WriteLine("\n=== DADOS DA TRANSAÇÃO PIX ===");
        Console.WriteLine($"Valor: {pix.Valor}");
        Console.WriteLine($"Data: {pix.Data}");
        Console.WriteLine($"Chave PIX: {pix.ChavePix}");

        Console.ReadLine();
    }
}