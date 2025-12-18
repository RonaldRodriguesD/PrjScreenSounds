class Album
{
    public Album(string nome)
    {
        Nome = nome;
    }
    private List<Musica> musicas = new List<Musica>();
    public string Nome { get;}
    public int DuracaoTotal => musicas.Sum(m => m.Duracao);

    public void InserirMusica(Musica musica)
    {
        musicas.Add(musica);
    }

    public void ExibirAlbum()
    {
        Console.WriteLine($"\nMúsicas do album {Nome}\n");
        foreach (var musica in musicas)
        {
            Console.WriteLine($"- {musica.Nome}");
            Console.WriteLine(musica.DescricaoResumida);
            Console.WriteLine("------------------------------------------------");
        }
        Console.WriteLine($"\nEste Álbum possui {DuracaoTotal} min de duração.");
    }
}