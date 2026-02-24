using ScreenSoundAPI.Modelos;

namespace ScreenSoundAPI.Filtros;

internal class LinqFilter
{
    public static void FiltrarTodosOsGenerosMusicas(List<Musica> musicas)
    {
        var todosOsGenerosMusicais = musicas.Select(generos => generos.Genero) // Seleciona apenas a propriedade "Genero" de cada música
                                      .Distinct() // Obtém os gêneros distintos (sem repetições)
                                      .ToList(); // Converte o resultado para uma lista
        Console.WriteLine("Lista de Gêneros Musicais");
        foreach (var genero in todosOsGenerosMusicais)
        {
            Console.WriteLine($"- Gênero: {genero}");
        }
    }

    public static void FiltrarArtistasPorGeneroMusical(List<Musica> musicas, string genero)
    {
        var artistasPorGeneroMusical = musicas.Where(musica => musica.Genero!.Contains(genero)) // Filtra as músicas que contêm o gênero especificado
                                            .Select(musica => musica.Artista) // Seleciona apenas a propriedade "Artista" de cada música filtrada
                                            .Distinct() // Remove artistas duplicados, caso haja mais de uma música do mesmo artista no mesmo gênero
                                            .ToList(); // Converte o resultado para uma lista
        Console.WriteLine($"Lista de Artistas do Gênero Musical: {genero}");
        foreach (var artista in artistasPorGeneroMusical)
        {
            Console.WriteLine($"- Artista: {artista}");
        }
    }

    public static void FiltrarMusicasDeUmArtista(List<Musica> musicas, string nomeDoArtista)
    {
        var musicasDeUmArtista = musicas.Where(musica => musica.Artista!.Equals(nomeDoArtista)) // Filtra as músicas que pertencem ao artista especificado. O 'Equals' é usado para comparar as strings de forma mais precisa, considerando diferenças de maiúsculas e minúsculas.
                                        .Select(musica => musica.Nome) // Seleciona apenas a propriedade "Nome" de cada música filtrada
                                        .ToList(); // Converte o resultado para uma lista
        Console.WriteLine($"Lista de Músicas do Artista: {nomeDoArtista}");
        foreach (var musica in musicasDeUmArtista)
        {
            Console.WriteLine($"- Música: {musica}");
        }
    }

    public static void FiltrarMusicasPorTonalidadeMusical(List<Musica> musicas, string tonalidade)
    {
        var musicasPorTonalidade = musicas.Where(musica => musica.Tonalidade!.Equals(tonalidade)) // Filtra as músicas que pertencem à tonalidade especificada. O 'Equals' é usado para comparar as strings de forma mais precisa, considerando diferenças de maiúsculas e minúsculas.
                                        .Select(musica => musica.Nome) // Seleciona apenas a propriedade "Nome" de cada música filtrada
                                        .ToList(); // Converte o resultado para uma lista
        Console.WriteLine($"Lista de Músicas na Tonalidade: {tonalidade}");
        foreach (var musica in musicasPorTonalidade)
        {
            Console.WriteLine($"- Música: {musica} -> Tonalidade: {tonalidade}");
        }
    }
}