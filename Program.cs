class Program
{
    private static void Main(string[] args)
    {
        IHabilidadeEspecial m = new Mago("Calos");
        IHabilidadeEspecial g = new Guerreiro("Lesma");
        IHabilidadeEspecial a = new Arqueiro("Rei");

        var personagens = new List<Personagem>()
        {
        new Guerreiro("Bob"),
        new Mago("Lia"),
        new Arqueiro("Noah")
        };


        List<IHabilidadeEspecial> lista = [m, g, a];

        foreach (var h in lista)
        {
            h.UsarHabilidade(personagens[0]);
        }
    }
}