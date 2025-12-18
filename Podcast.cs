class Podcast
{
    private List<Epsodio> epsodios = new();

    public Podcast(string nome, string host)
    {
        Nome = nome;
        Host = host;
    }
    public string Nome { get; }
    public string Host { get; }

    public int TotalEpsodios => epsodios.Count;

    public void AdicionarEpsodio(Epsodio epsodio)
    {
        epsodios.Add(epsodio);
    }   

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Podcast: {Nome}\nApresentador: {Host}\n");
        Console.WriteLine($"Esse podcast possui {TotalEpsodios} epsódios:");
        foreach (Epsodio epsodio in epsodios.OrderBy(e => e.Ordem))
        {
            Console.WriteLine(epsodio.Resumo);
        }
    }
}
