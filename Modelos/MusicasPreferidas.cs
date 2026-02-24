using System.Text.Json;

namespace ScreenSoundAPI.Modelos;

internal class MusicasPreferidas
{
    public string? Nome { get; set; }
    public List<Musica> ListaDeMusicasFavoritas { get; }

    // O construtor da classe 'MusicasPreferidas' é um método especial que é chamado quando uma nova instância da classe é criada.
    public MusicasPreferidas(string nome)
    {
        Nome = nome;
        ListaDeMusicasFavoritas = new List<Musica>();
    }

    public void AdicionarMusicaFavorita(Musica musica)
    {
        ListaDeMusicasFavoritas.Add(musica);
    }

    public void ExibirMusicasFavoritas()
    {
        Console.WriteLine($"Músicas favoritas de {Nome}:");
        foreach (var musica in ListaDeMusicasFavoritas)
        {
            Console.WriteLine($"- {musica.Nome} por {musica.Artista}");
        }
        Console.WriteLine();
    }

    // Serialização é o processo de converter um objeto em um formato que pode ser facilmente armazenado ou transmitido, como JSON ou XML. Desserialização é o processo inverso, onde um formato de dados é convertido de volta para um objeto. Esses processos são úteis para salvar o estado de um objeto, enviar dados pela rede ou armazenar informações em arquivos.
    public void GerarArquivoJson()
    {
        // 'new' sem o tipo do lado, significa que é um objeto anônimo, ou seja, um tipo de dado que é criado dinamicamente sem uma definição explícita de classe. Ele é útil para criar objetos simples e temporários sem a necessidade de definir uma classe completa. Neste caso, estamos criando um objeto anônimo com as propriedades 'nome' e 'musicas', que serão usadas para gerar o arquivo JSON.
        string json = JsonSerializer.Serialize(new
        {
            nome = Nome,
            musicas = ListaDeMusicasFavoritas,
        });
        string nomeDoArquivo = $"musicas-favoritas-{Nome}.json";

        File.WriteAllText(nomeDoArquivo, json); // O método 'File.WriteAllText' é usado para escrever o conteúdo do JSON em um arquivo. Ele recebe o nome do arquivo e o conteúdo a ser escrito como argumentos. Se o arquivo já existir, ele será sobrescrito; caso contrário, um novo arquivo será criado. O nome do arquivo é gerado dinamicamente usando o nome do usuário para garantir que cada usuário tenha seu próprio arquivo de músicas favoritas.
        Console.WriteLine($"Arquivo Json criado com sucesso em {Path.GetFullPath(nomeDoArquivo)}."); // O método 'Path.GetFullPath' é usado para obter o caminho completo do arquivo gerado, o que é útil para informar ao usuário onde o arquivo foi salvo no sistema. A mensagem é exibida no console para confirmar que o arquivo JSON foi criado com sucesso e para fornecer a localização do arquivo para o usuário.
    }

    public void GerarDocumentoTxt()
    {
        string nomeDoArquivo = $"musicas-favoritas-{Nome}.txt";
        using (StreamWriter arquivo = new StreamWriter(nomeDoArquivo))
        {
            arquivo.WriteLine($"Músicas favoritas do {Nome}\n");
            foreach (var musica in ListaDeMusicasFavoritas)
            {
                arquivo.WriteLine($"- {musica.Nome} por {musica.Artista}");
            }
        }
        Console.WriteLine($"Arquivo '.txt' gerado com sucesso em {Path.GetFullPath(nomeDoArquivo)}.");
    }
}
