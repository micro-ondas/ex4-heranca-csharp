class Arqueiro : Personagem, IHabilidadeEspecial
{
    public int Flechas { get; private set; }
    public Arqueiro(string nome) : base(nome, 150)
    {
        Flechas = 10;
    }

    public override void Atacar(Personagem alvo)
    {
        if (Flechas >= 1)
        {
            Console.WriteLine($"{Nome} atirou em {alvo.Nome} causando 10 de dano");
            alvo.ReceberDano(10);
            Flechas -= 1;
        }
        else
            Console.WriteLine("Flechas esgotadas");
    }

    public void UsarHabilidade(Personagem alvo)
    {
        Console.WriteLine($"{Nome} lançou chuva de flechas causando 30 de dano em {alvo.Nome}!");
        alvo.ReceberDano(30);
        Flechas -= 2;
    }
}