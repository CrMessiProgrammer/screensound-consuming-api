using ScreenSoundAPI.Modelos;

namespace ScreenSoundAPI.Filtros;

internal class LinqOrder
{
    public static void ExibirListaDeArtistasOrdenados(List<Musica> musicas)
    {
        var artistasOrdenados = musicas.OrderBy(musica => musica.Artista) // Ordena as músicas pelo nome do artista
                                      .Select(musica => musica.Artista) // Seleciona apenas a propriedade "Artista" de cada música
                                      .Distinct() // Remove artistas duplicados, caso haja mais de uma música do mesmo artista
                                      .ToList(); // Converte o resultado para uma lista
        Console.WriteLine("Lista de Artistas Ordenados");
        foreach (var artista in artistasOrdenados)
        {
            Console.WriteLine($"- Artista: {artista}");
        }
    }

    public static void ExibirListaDeArtistasPorGeneroMusicalOrdenados(List<Musica> musicas, string genero)
    {
        var ArtistasPorGeneroMusicalOrdenados = musicas.OrderBy(musica => musica.Artista) // Ordena as músicas pelo nome do artista
                                            .Where(musica => musica.Genero!.Contains(genero)) // Filtra as músicas que contêm o gênero especificado
                                            .Select(musica => musica.Artista) // Seleciona apenas a propriedade "Artista" de cada música filtrada
                                            .Distinct() // Remove artistas duplicados, caso haja mais de uma música do mesmo artista no mesmo gênero
                                            .ToList(); // Converte o resultado para uma lista
        Console.WriteLine($"Lista Ordenada de Artistas do Gênero Musical: {genero}");
        foreach (var artista in ArtistasPorGeneroMusicalOrdenados)
        {
            Console.WriteLine($"- Artista: {artista}");
        }
    }

    public static void ExibirListaDeMusicasDeUmArtistaOrdenados(List<Musica> musicas, string nomeDoArtista)
    {
        var musicasDeUmArtistaOrdenados = musicas.OrderBy(musica => musica.Nome) // Ordena as músicas pelo nome da música
                                        .Where(musica => musica.Artista!.Equals(nomeDoArtista)) // Filtra as músicas que pertencem ao artista especificado. O 'Equals' é usado para comparar as strings de forma mais precisa, considerando diferenças de maiúsculas e minúsculas.
                                        .Select(musica => musica.Nome) // Seleciona apenas a propriedade "Nome" de cada música filtrada
                                        .ToList(); // Converte o resultado para uma lista
        Console.WriteLine($"Lista de Músicas do Artista: {nomeDoArtista}");
        foreach (var musica in musicasDeUmArtistaOrdenados)
        {
            Console.WriteLine($"- Música: {musica}");
        }
    }
}
