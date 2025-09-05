using System;
using System.Collections.Generic;

class Contato
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Telefone { get; set; }
}

class Program
{
    static List<Contato> contatos = new List<Contato>();
    static int contadorId = 1;

    static void Main()
    {
        int opcao;
        do
        {
            Console.WriteLine("\n=== Sistema de Cadastro de Contatos ===");
            Console.WriteLine("1 - Cadastrar contato");
            Console.WriteLine("2 - Listar contatos");
            Console.WriteLine("3 - Atualizar contato");
            Console.WriteLine("4 - Excluir contato");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida!");
                continue;
            }

            switch (opcao)
            {
                case 1: CadastrarContato(); break;
                case 2: ListarContatos(); break;
                case 3: AtualizarContato(); break;
                case 4: ExcluirContato(); break;
                case 0: Console.WriteLine("Saindo..."); break;
                default: Console.WriteLine("Opção inválida!"); break;
            }

        } while (opcao != 0);
    }

    static void CadastrarContato()
    {
        Console.Write("Digite o nome: ");
        string nome = Console.ReadLine();

        Console.Write("Digite o telefone: ");
        string telefone = Console.ReadLine();

        contatos.Add(new Contato { Id = contadorId++, Nome = nome, Telefone = telefone });
        Console.WriteLine("✅ Contato cadastrado com sucesso!");
    }

    static void ListarContatos()
    {
        Console.WriteLine("\n--- Lista de Contatos ---");
        if (contatos.Count == 0)
        {
            Console.WriteLine("Nenhum contato cadastrado.");
            return;
        }

        foreach (var c in contatos)
        {
            Console.WriteLine($"ID: {c.Id} | Nome: {c.Nome} | Telefone: {c.Telefone}");
        }
    }

    static void AtualizarContato()
    {
        Console.Write("Digite o ID do contato a ser atualizado: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var contato = contatos.Find(c => c.Id == id);
            if (contato != null)
            {
                Console.Write("Novo nome: ");
                contato.Nome = Console.ReadLine();

                Console.Write("Novo telefone: ");
                contato.Telefone = Console.ReadLine();

                Console.WriteLine("✅ Contato atualizado com sucesso!");
            }
            else
            {
                Console.WriteLine("Contato não encontrado!");
            }
        }
    }

    static void ExcluirContato()
    {
        Console.Write("Digite o ID do contato a ser excluído: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var contato = contatos.Find(c => c.Id == id);
            if (contato != null)
            {
                contatos.Remove(contato);
                Console.WriteLine("🗑️ Contato excluído com sucesso!");
            }
            else
            {
                Console.WriteLine("Contato não encontrado!");
            }
        }
    }
}
