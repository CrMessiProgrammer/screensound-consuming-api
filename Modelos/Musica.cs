using System.Text.Json.Serialization;

namespace ScreenSoundAPI.Modelos;

internal class Musica
{
    private string[] tonalidades = { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" };

    // Aqui passamos o nome da música, e o JsonPropertyName é para mapear a propriedade "song" do JSON para a propriedade "Nome" da nossa classe Musica. Isso é útil para garantir que os nomes das propriedades em nosso código possam ser diferentes dos nomes usados no JSON, facilitando a leitura e manutenção do código.
    [JsonPropertyName("song")]
    public string? Nome { get; set; } // // '?' indica que a propriedade pode ser nula, ou seja, pode não conter um valor. Isso é útil para lidar com casos em que os dados do JSON podem estar ausentes ou incompletos, evitando erros de referência nula no código.

    [JsonPropertyName("artist")]
    public string? Artista { get; set; } // '?' indica que a propriedade pode ser nula, ou seja, pode não conter um valor. Isso é útil para lidar com casos em que os dados do JSON podem estar ausentes ou incompletos, evitando erros de referência nula no código.

    [JsonPropertyName("duration_ms")]
    public int Duracao { get; set; }

    [JsonPropertyName("genre")]
    public string? Genero { get; set; } // '?' indica que a propriedade pode ser nula, ou seja, pode não conter um valor. Isso é útil para lidar com casos em que os dados do JSON podem estar ausentes ou incompletos, evitando erros de referência nula no código.

    [JsonPropertyName("key")]
    public int Key { get; set; }

    public string Tonalidade {
        get
        {
            if (Key >= 0 && Key < tonalidades.Length) // Verifica se a chave está dentro do intervalo válido para acessar o array de tonalidades. Se estiver, retorna a tonalidade correspondente; caso contrário, retorna uma mensagem indicando que a tonalidade é desconhecida.
            {
                return tonalidades[Key]; // Retorna a tonalidade correspondente à chave, acessando o array de tonalidades usando o valor da chave como índice.
            }
            else
            {
                return "Tonalidade desconhecida";
            }
        }
    }

    public void ExibirDetalhesDaMusica()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Artista: {Artista}");
        Console.WriteLine($"Duração: {Duracao/1000} (s)");
        Console.WriteLine($"Gênero: {Genero}");
        Console.WriteLine($"Tonalidade: {Tonalidade}");
    }
}
