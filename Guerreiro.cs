class Guerreiro : Personagem, IHabilidadeEspecial
{
    public Guerreiro(string nome) : base(nome, 200)
    {
    }

    public override void Atacar(Personagem alvo)
    {
        Console.WriteLine($"{Nome} atacou {alvo.Nome} causando 20 de dano");
        alvo.ReceberDano(20);
    }

    public void UsarHabilidade(Personagem alvo)
    {
        Console.WriteLine($"{Nome} usou ataque carregado causando 40 de dano em {alvo.Nome}!");
        alvo.ReceberDano(40);
    }
}
