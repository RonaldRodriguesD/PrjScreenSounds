// Screen Sound


string msgDeBoasVindas = "Boas Vindas ao Screen Sounds";

//List<string> bandas = new List<string> { "AC/DC", "The Beatles", "Guns N' Roses"};

Dictionary<string, List<int>> bandas = new Dictionary<string, List<int>>();
bandas.Add("AC/DC", new List<int> { 10, 8, 9 });
bandas.Add("Guns N' Roses", new List<int> { 10, 9, 10 });
bandas.Add("The Beatles", new List<int>());

void ExibirBoasVindas()
{
    Console.WriteLine(@"
        
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░░██████╗
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗██╔════╝
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║╚█████╗░
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║░╚═══██╗
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░╚═════╝░        

    ");
    Console.WriteLine(msgDeBoasVindas);

    Musica musica = new Musica();
    musica.Nome = "November Rain";
    musica.Artista = "Guns N' Roses";
    musica.Duracao = 856;
    musica.Disponivel = false;
    Console.WriteLine(musica.DescricaoResumida);
    musica.ExibirFichaTecnica();
}

void ExibirTitulo(string titulo)
{
    int quant = titulo.Length;
    string borda = string.Empty.PadLeft(quant + 6, '=');
    Console.WriteLine(borda);
    Console.WriteLine("== " + titulo + " ==");
    Console.WriteLine(borda + "\n");
}

void ExibirMenu()
{
    ExibirBoasVindas();
    ExibirTitulo("Menu");
    Console.WriteLine("------------------------------------");
    Console.WriteLine("Digite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para listar bandas");
    Console.WriteLine("Digite 3 para avaliar uma banda");
    Console.WriteLine("Digite 4 para ver a avaliação de uma banda");
    Console.WriteLine("Digite 0 para sair");
    Console.WriteLine("------------------------------------");

    Console.Write("\nDigite sua opção: ");
    string opcao = Console.ReadLine()!;
    int opcaoNum = int.Parse(opcao);

    switch (opcaoNum) 
    {
        case 1: RegistrarBanda();
            break;
        case 2: ListarBandas();
            break;
        case 3: AvaliarBanda();
            break;
        case 4: VerAvaliacaoBanda();
            break;
        case 0: Console.WriteLine("Saindo...");
            break;
        default: Console.WriteLine("Opção " + opcaoNum + " não é válida!!!");
            break;
    }
    Thread.Sleep(3000);
    Console.Clear();
    ExibirMenu();
}

void RegistrarBanda()
{
    Console.Clear();
    ExibirTitulo("Registro de Banda");
    Console.Write("Digite o nome da banda que deseja registrar: ");
    string nomeBanda = Console.ReadLine()!;
    bandas.Add(nomeBanda, new List<int>());
    Console.WriteLine($"Banda {nomeBanda} registrada com sucesso!");
    Thread.Sleep(2000);
    Console.Clear();
    ExibirMenu();
};

void ListarBandas()
{
    Console.Clear();
    ExibirTitulo("Listagem de Bandas");
    Console.WriteLine("--------------------------------");
    foreach(string banda in bandas.Keys)
    {
        Console.WriteLine("- " + banda);
    }
    Console.WriteLine("--------------------------------");
    Console.WriteLine("Digite qualquer tecla para voltar ao menu");
    Console.ReadKey();
    Console.Clear();
    ExibirMenu();
}
    
void AvaliarBanda()
{
    Console.Clear();
    ExibirTitulo("Avaliar Banda");
    Console.Write("Digite a banda que deseja avaliar: ");
    string nomeBanda = Console.ReadLine()!;
    if (bandas.ContainsKey(nomeBanda))
    {
        Console.Write($"Qual nota a banda {nomeBanda} merece?: ");
        int nota = int.Parse(Console.ReadLine()!);
        bandas[nomeBanda].Add(nota);
        Console.WriteLine($"Nota {nota} registrada para a banda {nomeBanda}!");
        Thread.Sleep(2000);
        Console.Clear();
        ExibirMenu();
    }
    else
    {
        Console.WriteLine($"\nA banda {nomeBanda} não foi encontrada!");
        Console.WriteLine("Digite qualquer tecla para voltar ao menu...");
        Console.ReadKey();
        Console.Clear();
        ExibirMenu();
    }
}

void VerAvaliacaoBanda()
{
    Console.Clear();
    ExibirTitulo("Avaliação de Banda");
    Console.Write("Digite qual banda deseja ver a avaliação: ");
    string nomeBanda = Console.ReadLine()!;
    if (bandas.ContainsKey(nomeBanda))
    {
        List<int> notasBanda = bandas[nomeBanda];
        if (notasBanda.Count == 0)
        {
            Console.WriteLine("A banda ainda não possui avaliação!");
        } else
        {
            double media = Math.Round(notasBanda.Average());
            Console.WriteLine($"\nA avaliação da banda {nomeBanda} é {media}");
        }
        Console.WriteLine("\n\nDigite qualquer tecla para voltar ao menu...");
        Console.ReadKey();
        Console.Clear();
        ExibirMenu();
    } else
    {
        Console.WriteLine($"\nA banda {nomeBanda} não foi encontrada!");
        Console.WriteLine("Digite qualquer tecla para voltar ao menu...");
        Console.ReadKey(); 
        Console.Clear();
        ExibirMenu();
    }
}

ExibirMenu();