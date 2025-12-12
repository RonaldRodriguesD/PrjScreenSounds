// Screen Sound


string msgDeBoasVindas = "Boas Vindas ao Screen Sounds";

//List<string> bandas = new List<string> { "AC/DC", "The Beatles", "Guns N' Roses"};

Dictionary<string, List<int>> bandas = new Dictionary<string, List<int>>();
bandas.Add("AC/DC", new List<int> { 10, 8, 9 });
bandas.Add("Guns N' Roses", new List<int> { 10, 9, 10 });
bandas.Add("The Beatles", new List<int>());

void ExibeBoasVindas()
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
}

void ExibeTitulo(string titulo)
{
    int quant = titulo.Length;
    string borda = string.Empty.PadLeft(quant + 4, '=');
    Console.WriteLine(borda);
    Console.WriteLine("= " + titulo + " =");
    Console.WriteLine(borda + "\n");
}

void ExibirMenu()
{
    ExibeBoasVindas();
    ExibeTitulo("Menu");
    Console.WriteLine("------------------------------------");
    Console.WriteLine("Digite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para listar bandas");
    Console.WriteLine("Digite 3 para avaliar uma banda");
    Console.WriteLine("Digite 4 para ver media de uma banda");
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
        case 3: Console.WriteLine("Você escolheu a opção " + opcaoNum);
            break;
        case 4: Console.WriteLine("Você escolheu a opção " + opcaoNum);
            break;
        case 0: Console.WriteLine("Saindo...");
            break;
        default: Console.WriteLine("Opção " + opcaoNum + " não é válida!!!");
            break;
    }
}

void RegistrarBanda()
{
    Console.Clear();
    ExibeTitulo("Registro de Banda");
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
    ExibeTitulo("Listagem de Bandas");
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
    ExibeTitulo("Avaliar de Banda");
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
        Console.WriteLine("Digite qualquer tecla para voltar ao menu");
        Console.ReadKey();
        Console.Clear();
        ExibirMenu();
    }
}
ExibirMenu();
