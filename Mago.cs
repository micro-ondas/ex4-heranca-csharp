class Mago : Personagem, IHabilidadeEspecial
{
    public int Mana { get; private set; }
    public Mago(string nome) : base(nome, 120)
    {
        Mana = 100;
    }
    public override void Atacar(Personagem alvo)
    {
        if (Mana >= 10)
        {
            Console.WriteLine($"{Nome} laçou uma magia em {alvo.Nome} causando 20 de dano");
            alvo.ReceberDano(20);
            Mana -= 10;
        }
        else
            Console.WriteLine("Mana insuficiente");
    }

    public void UsarHabilidade(Personagem alvo)
    {
        Console.WriteLine($"{Nome} lançou bola de fogo causando 50 de dano em {alvo.Nome}!");
        alvo.ReceberDano(50);
        Mana -= 30;
    }
}