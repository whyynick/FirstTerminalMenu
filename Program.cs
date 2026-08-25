using System.Collections;
using System.Data.Common;
using System.Linq.Expressions;

List<Personagem> personagens = new List<Personagem>();

Personagem heroi = new Personagem
{
    Id = 0,
    Nome = "Darkage",
    Classe = "Vilão",
    PontosVida = 1000
};

Personagem vilao = new Personagem
{
    Id = 1,
    Nome = "Whiteage",
    Classe = "Herói",
    PontosVida = 1000
};

personagens.Add(heroi);

int ProximoId = 2;
bool Continuar = true;

while (Continuar)
{
    Console.WriteLine("Menu:");
    Console.WriteLine("01 - Cadastrar Personagem");
    Console.WriteLine("02 - Listar Personagens");
    Console.WriteLine("03 = Sair do Menu");
    
    Console.WriteLine("Digite a Opção: ");
    string opcao = Console.ReadLine();

    switch (int.Parse(opcao))
    {
        case 1 :
            Personagem novo = new Personagem{Id=ProximoId};
            Console.WriteLine("Digite o nome do personagem");
            novo.Nome = Console.ReadLine();
            Console.Write("Digite a classe do personagem:");
            novo.Classe = Console.ReadLine();
            Console.Write("Digite a quantidade de pontos de vida do personagem:");
            novo.PontosVida = int.Parse(Console.ReadLine());

            personagens.Add(novo);
            ProximoId++;
            Console.WriteLine("Personagem cadastrado");
            break;
        
        case 2:
            foreach(var p in personagens)
                Console.WriteLine($"|ID: {p.Id} | NOME: {p.Nome} | CLASSE: {p.Classe} | HP: {p.PontosVida}|");
            break;
    

        case 3:
            Continuar = false;
            break;
        
        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}
