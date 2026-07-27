using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doceria
{
    internal class ItemCardapio
    {
        public int Id { get; private set; }
        public string Nome { get; set; }
        public string Categoria { get; set; }
        public double PrecoBase { get; set; }
        public bool EstaDisponivel { get; private set; }

        public ItemCardapio(int id, string nome, string categoria, double precoBase, bool estaDisponivel)
        {


            Id = new Random().Next(1, 1000);
            Nome = nome;
            Categoria = categoria;

            if (precoBase <= 0)
                throw new ArgumentException("O preço base deve ser maior que zero.", nameof(precoBase));
            PrecoBase = precoBase;

            EstaDisponivel = estaDisponivel;
        }

        public void AlternarStatus()
        {
            if (EstaDisponivel == true)
            {
                Console.WriteLine("Status Alterado para Indisponivel");
                EstaDisponivel = false;
            }
            else
            {
                Console.WriteLine("Status Alterado para Disponivel");
                EstaDisponivel = true;
            }
        }

        public void AplicarDesconto(double porcentagem)
        {
            if (porcentagem < 0 || porcentagem > 30)
                throw new ArgumentException("A porcentagem de desconto deve estar entre 0 e 30%.", nameof(porcentagem));
            double desconto = PrecoBase * (porcentagem / 100);
            double novoPreco = PrecoBase - desconto;
            if (novoPreco <= 0)
                throw new InvalidOperationException("O preço com desconto não pode ser menor ou igual a zero.");
            Console.WriteLine($"Preço original: {PrecoBase:C}. Novo preço com {porcentagem}% de desconto: {novoPreco:C}.");
        }

        public void AlterarPreco(double novoPreco)
        {

            while (true)
            {
                Console.Write("Digite o novo preço: ");
                if (double.TryParse(Console.ReadLine(), out novoPreco) && novoPreco > 0)
                    break;
                Console.WriteLine("Preço inválido. Digite um valor maior que zero.");
            }
            PrecoBase = novoPreco;
            Console.WriteLine($"Preço alterado com sucesso para {PrecoBase:C}.");


        }
    }
}