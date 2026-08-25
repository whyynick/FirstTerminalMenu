public class Personagem
{
    public int Id { get; init; }
    public string Nome { get; set; } = string.Empty;
    public string Classe {get; set;} = string.Empty;

    private int _pontosVida;

    public int PontosVida
    {
        get
        {
            return _pontosVida;
        }
        set
        {
            if (value >= 1)
            {
                _pontosVida = value;
            }
            
            else
            {
                Console.WriteLine("O número de pontos de vida não pode ser menor que 1!");
            }
            
           

        }
    }
    
    public void ShowStats(){ 
        Console.WriteLine("=============================");
        Console.WriteLine("Id: "+Id);
        Console.WriteLine("Nome: "+Nome);
        Console.WriteLine("Classe: "+Classe);
        Console.WriteLine("HP: "+PontosVida);
        Console.WriteLine("=============================");
    }


}