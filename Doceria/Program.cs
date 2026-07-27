using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doceria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<ItemCardapio> listaCardapio = new List<ItemCardapio>();
            int proximoId = 1;
            bool sair = false;

            while (!sair)
            {
                Console.WriteLine("\n--- MENU DOCERIA ---");
                Console.WriteLine("1 - Cadastrar Item");
                Console.WriteLine("2 - Listar Cardápio");
                Console.WriteLine("3 - Alterar Preço / Aplicar Desconto");
                Console.WriteLine("4 - Pausar / Reativar Vendas");
                Console.WriteLine("5 - Remover Item");
                Console.WriteLine("6 - Sair");
                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        // Cadastrar Item
                        Console.Write("Nome: ");
                        string nome = Console.ReadLine();
                        Console.Write("Categoria: ");
                        string categoria = Console.ReadLine();
                        double precoBase;
                        while (true)
                        {
                            Console.Write("Preço Base: ");
                            if (double.TryParse(Console.ReadLine(), out precoBase) && precoBase > 0)
                                break;
                            Console.WriteLine("Preço inválido. Digite um valor maior que zero.");
                        }
                        Console.Write("Disponível para venda? (s/n): ");
                        bool disponivel = Console.ReadLine().Trim().ToLower() == "s";
                        try
                        {
                            var item = new ItemCardapio(proximoId++, nome, categoria, precoBase, disponivel);
                            listaCardapio.Add(item);
                            Console.WriteLine("Item cadastrado com sucesso!");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Erro ao cadastrar item: {ex.Message}");
                        }
                        break;

                    case "2":
                        // Listar Cardápio
                        Console.WriteLine("\n--- ITENS DO CARDÁPIO ---");
                        foreach (var item in listaCardapio)
                        {
                            Console.WriteLine($"ID: {item.Id} | Nome: {item.Nome} | Categoria: {item.Categoria} | Preço: {item.PrecoBase:C} | Disponível: {(item.EstaDisponivel ? "Sim" : "Não")}");
                        }
                        if (!listaCardapio.Any())
                            Console.WriteLine("Nenhum item cadastrado.");
                        break;

                    case "3":
                        // Alterar Preço / Aplicar Desconto
                        Console.Write("Informe o ID do item: ");
                        int idAlterar;
                        if (int.TryParse(Console.ReadLine(), out idAlterar))
                        {
                            var item = listaCardapio.FirstOrDefault(x => x.Id == idAlterar);
                            if (item != null)
                            {
                                Console.WriteLine("1 - Alterar Preço");
                                Console.WriteLine("2 - Aplicar Desconto (%)");
                                string subopcao = Console.ReadLine();
                                if (subopcao == "1")
                                {
                                    double novoPreco;
                                    while (true)
                                    {
                                        Console.Write("Novo preço: ");
                                        if (double.TryParse(Console.ReadLine(), out novoPreco) && novoPreco > 0)
                                            break;
                                        Console.WriteLine("Preço inválido. Digite um valor maior que zero.");
                                    }
                                    
                                    item.AlterarPreco(novoPreco);
                                    Console.WriteLine("Preço alterado com sucesso!");
                                }
                                else if (subopcao == "2")
                                {
                                    double desconto;
                                    while (true)
                                    {
                                        Console.Write("Desconto (%): ");
                                        if (double.TryParse(Console.ReadLine(), out desconto) && desconto > 0 && desconto < 100)
                                            break;
                                        Console.WriteLine("Desconto inválido. Digite um valor entre 0 e 100.");
                                    }
                                    item.AplicarDesconto(desconto);
                                    Console.WriteLine("Desconto aplicado com sucesso!");
                                }
                                else
                                {
                                    Console.WriteLine("Opção inválida.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Item não encontrado.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("ID inválido.");
                        }
                        break;

                    case "4":
                        / Pausar / Reativar Vendas
                        Console.Write("Informe o ID do item: ");
                        int idDisp;
                        if (int.TryParse(Console.ReadLine(), out idDisp))
                        {
                            var item = listaCardapio.FirstOrDefault(x => x.Id == idDisp);
                            if (item != null)
                            {
                                Console.WriteLine("1 - Pausar Vendas");
                                Console.WriteLine("2 - Reativar Vendas");
                                string subopcao = Console.ReadLine();
                                if (subopcao == "1")
                                {
                                    item.AlternarStatus();
                                    Console.WriteLine("Vendas pausadas.");
                                }
                                else if (subopcao == "2")
                                {
                                    item.AlternarStatus();
                                    Console.WriteLine("Vendas reativadas.");
                                }
                                else
                                {
                                    Console.WriteLine("Opção inválida.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Item não encontrado.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("ID inválido.");
                        }
                        break;

                    case "5":
                        // Remover Item
                        Console.Write("Informe o ID do item para remover: ");
                        int idRemover;
                        if (int.TryParse(Console.ReadLine(), out idRemover))
                        {
                            var item = listaCardapio.FirstOrDefault(x => x.Id == idRemover);
                            if (item != null)
                            {
                                listaCardapio.Remove(item);
                                Console.WriteLine("Item removido com sucesso.");
                            }
                            else
                            {
                                Console.WriteLine("Item não encontrado.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("ID inválido.");
                        }
                        break;

                    case "6":
                        sair = true;
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }
    }
}