using System;
using System.Collections.Generic;
using System.Linq;

public class Funcionario
{
    public int Id;
    public string Nome;
    public decimal Salario;
    public DateTime DataAdmissao;
    public int Tipo;
}

// Classe principal
public class Program
{
    static List<Funcionario> funcionarios = new List<Funcionario>();
    
    static void Main()
    {
        // Adicionando funcionários para teste
        funcionarios.Add(new Funcionario { Id = 1, Nome = "Ana", Salario = 3000, DataAdmissao = DateTime.Now.AddDays(-10), Tipo = 1 });
        funcionarios.Add(new Funcionario { Id = 2, Nome = "Carlos", Salario = 5000, DataAdmissao = DateTime.Now.AddDays(-5), Tipo = 2 });
        funcionarios.Add(new Funcionario { Id = 3, Nome = "Maria", Salario = 2500, DataAdmissao = DateTime.Now.AddDays(-2), Tipo = 1 });
        funcionarios.Add(new Funcionario { Id = 4, Nome = "João", Salario = 4000, DataAdmissao = DateTime.Now.AddDays(-1), Tipo = 3 });
        funcionarios.Add(new Funcionario { Id = 5, Nome = "Paula", Salario = 3500, DataAdmissao = DateTime.Now, Tipo = 2 });
        
        while (true)
        {
            Console.WriteLine("\n=== MENU FUNCIONÁRIOS ===");
            Console.WriteLine("a) Obter por Nome");
            Console.WriteLine("b) Funcionários Recentes");
            Console.WriteLine("c) Estatísticas");
            Console.WriteLine("d) Adicionar Funcionário");
            Console.WriteLine("e) Validar Nome");
            Console.WriteLine("f) Obter por Tipo");
            Console.WriteLine("x) Sair");
            Console.Write("Opção: ");
            
            string opcao = Console.ReadLine().ToLower();
            
            if (opcao == "a") ObterPorNome();
            else if (opcao == "b") ObterFuncionariosRecentes();
            else if (opcao == "c") ObterEstatisticas();
            else if (opcao == "d") AdicionarFuncionario();
            else if (opcao == "e") ValidarNome();
            else if (opcao == "f") ObterPorTipo();
            else if (opcao == "x") break;
            else Console.WriteLine("Opção inválida!");
        }
    }
    
    // a) Obter por Nome
    static void ObterPorNome()
    {
        Console.Write("Digite o nome: ");
        string nome = Console.ReadLine();
        
        var encontrado = funcionarios.FirstOrDefault(f => 
            f.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase));
        
        if (encontrado != null)
        {
            Console.WriteLine($"Encontrado: ID {encontrado.Id}, {encontrado.Nome}, Salário: R$ {encontrado.Salario}");
        }
        else
        {
            Console.WriteLine("Funcionário não encontrado!");
        }
    }
    
    // b) Funcionários Recentes
    static void ObterFuncionariosRecentes()
    {
        // Remove funcionários com ID menor que 4
        for (int i = funcionarios.Count - 1; i >= 0; i--)
        {
            if (funcionarios[i].Id < 4)
            {
                funcionarios.RemoveAt(i);
            }
        }
        
        // Ordena por salário decrescente
        funcionarios.Sort((f1, f2) => f2.Salario.CompareTo(f1.Salario));
        
        Console.WriteLine("Funcionários recentes:");
        foreach (var func in funcionarios)
        {
            Console.WriteLine($"ID: {func.Id}, Nome: {func.Nome}, Salário: R$ {func.Salario}");
        }
    }
    
    // c) Estatísticas
    static void ObterEstatisticas()
    {
        int quantidade = funcionarios.Count;
        decimal soma = 0;
        
        foreach (var func in funcionarios)
        {
            soma += func.Salario;
        }
        
        Console.WriteLine($"Quantidade: {quantidade}");
        Console.WriteLine($"Soma salários: R$ {soma:F2}");
    }
    
    // d) Validar ao adicionar funcionário
    static void AdicionarFuncionario()
    {
        Console.Write("ID: ");
        int id = int.Parse(Console.ReadLine());
        
        Console.Write("Nome: ");
        string nome = Console.ReadLine();
        
        Console.Write("Salário: ");
        decimal salario = decimal.Parse(Console.ReadLine());
        
        Console.Write("Data admissão (dd/MM/yyyy): ");
        DateTime data = DateTime.Parse(Console.ReadLine());
        
        Console.Write("Tipo: ");
        int tipo = int.Parse(Console.ReadLine());
        
        // Validações
        if (salario <= 0)
        {
            Console.WriteLine("Erro: Salário deve ser maior que zero!");
            return;
        }
        
        if (data < DateTime.Today)
        {
            Console.WriteLine("Erro: Data não pode ser anterior à hoje!");
            return;
        }
        
        if (nome.Length < 2)
        {
            Console.WriteLine("Erro: Nome deve ter pelo menos 2 caracteres!");
            return;
        }
        
        funcionarios.Add(new Funcionario 
        { 
            Id = id, 
            Nome = nome, 
            Salario = salario, 
            DataAdmissao = data, 
            Tipo = tipo 
        });
        
        Console.WriteLine("Funcionário adicionado!");
    }
    
    // e) Validar Nome
    static void ValidarNome()
    {
        Console.Write("Digite o nome: ");
        string nome = Console.ReadLine();
        
        if (nome.Length < 2)
        {
            Console.WriteLine("Nome inválido! Deve ter pelo menos 2 caracteres.");
        }
        else
        {
            Console.WriteLine("Nome válido!");
        }
    }
    
    // f) Obter por Tipo
    static void ObterPorTipo()
    {
        Console.Write("Digite o tipo: ");
        int tipo = int.Parse(Console.ReadLine());
        
        var lista = new List<Funcionario>();
        
        foreach (var func in funcionarios)
        {
            if (func.Tipo == tipo)
            {
                lista.Add(func);
            }
        }
        
        if (lista.Count > 0)
        {
            Console.WriteLine($"Funcionários do tipo {tipo}:");
            foreach (var func in lista)
            {
                Console.WriteLine($"ID: {func.Id}, Nome: {func.Nome}, Salário: R$ {func.Salario}");
            }
        }
        else
        {
            Console.WriteLine("Nenhum funcionário deste tipo!");
        }
    }
}