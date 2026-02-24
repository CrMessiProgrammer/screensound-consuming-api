using ScreenSoundAPI.Modelos;
using ScreenSoundAPI.Filtros;
using System.Text.Json;

// A convenção é chamar de 'client' a instância de HttpClient, pois ela é usada para fazer requisições HTTP. O código dentro do bloco 'using' garante que os recursos do HttpClient sejam liberados corretamente após o uso, evitando vazamentos de memória. O método 'GetStringAsync' é assíncrono e retorna uma tarefa que, quando concluída, contém a resposta da requisição como uma string. O uso de 'await' permite que o programa continue executando outras tarefas enquanto aguarda a resposta, sem bloquear o thread principal. Se ocorrer algum erro durante a requisição, ele será capturado e exibido no console.
using (HttpClient client = new HttpClient())
{
    try
    {
        // Aguarda a resposta da requisição e armazena o conteúdo em uma string
        // 'await' é usado para esperar a conclusão da tarefa assíncrona sem bloquear o thread principal
        string resposta = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");

        Console.WriteLine(resposta); // Exibe a resposta JSON no console para verificar o conteúdo recebido da API. Isso é útil para depuração e para entender a estrutura dos dados que serão desserializados posteriormente.

        // 'JsonSerializer.Deserialize' é usado para converter a string JSON em uma lista de objetos do tipo 'Musica'. A classe 'Musica' deve estar definida para corresponder à estrutura dos dados JSON para que a desserialização funcione corretamente.
        var musicas = JsonSerializer.Deserialize<List<Musica>>(resposta)!;

        Console.WriteLine(musicas.Count); // O operador '!' é usado para indicar que a variável 'musicas' não é nula, mesmo que o tipo de retorno de 'JsonSerializer.Deserialize' seja nullable. Isso é necessário porque o método pode retornar null se a desserialização falhar, mas neste caso, estamos assumindo que a resposta JSON é válida e contém uma lista de músicas.

        musicas[0].ExibirDetalhesDaMusica(); // Acessa o primeiro elemento da lista 'musicas' e chama o método 'ExibirDetalhesDaMusica' para exibir os detalhes da música no console.

        LinqFilter.FiltrarTodosOsGenerosMusicas(musicas); // Chama o método 'FiltrarTodosOsGenerosMusicas' da classe 'LinqFilter', passando a lista de músicas como argumento. Este método provavelmente utiliza LINQ para filtrar as músicas por gênero e exibir os resultados no console.

        LinqOrder.ExibirListaDeArtistasOrdenados(musicas); // Chama o método 'ExibirListaDeArtistasOrdenados' da classe 'LinqOrder', passando a lista de músicas como argumento. Este método provavelmente utiliza LINQ para ordenar as músicas por artista e exibir os resultados no console.

        LinqFilter.FiltrarArtistasPorGeneroMusical(musicas, "rock"); // Chama o método 'FiltrarArtistasPorGeneroMusical' da classe 'LinqFilter', passando a lista de músicas e o gênero "rock" como argumentos. Este método provavelmente utiliza LINQ para filtrar as músicas que pertencem ao gênero "rock" e exibir os artistas correspondentes no console.
        LinqOrder.ExibirListaDeArtistasPorGeneroMusicalOrdenados(musicas, "rock"); // Chama o método 'ExibirListaDeArtistasPorGeneroMusicalOrdenados' da classe 'LinqOrder', passando a lista de músicas e o gênero "rock" como argumentos. Este método provavelmente utiliza LINQ para ordenar os artistas por nome dentro do gênero "rock" e exibir os resultados no console.

        LinqFilter.FiltrarMusicasDeUmArtista(musicas, "U2"); // Chama o método 'FiltrarMusicasDeUmArtista' da classe 'LinqFilter', passando a lista de músicas e o nome do artista "U2" como argumentos. Este método provavelmente utiliza LINQ para filtrar as músicas que pertencem ao artista "U2" e exibir os nomes das músicas correspondentes no console.
        LinqOrder.ExibirListaDeMusicasDeUmArtistaOrdenados(musicas, "U2"); // Chama o método 'ExibirListaDeMusicasDeUmArtistaOrdenados' da classe 'LinqOrder', passando a lista de músicas e o nome do artista "U2" como argumentos. Este método provavelmente utiliza LINQ para ordenar as músicas por nome dentro do artista "U2" e exibir os resultados no console.

        LinqFilter.FiltrarMusicasPorTonalidadeMusical(musicas, "C#"); // Chama o método 'FiltrarMusicasPorTonalidadeMusical' da classe 'LinqFilter', passando a lista de músicas e a tonalidade "C" como argumentos. Este método provavelmente utiliza LINQ para filtrar as músicas que pertencem à tonalidade "C" e exibir os nomes das músicas correspondentes no console.
        
        var musicasPreferidas = new MusicasPreferidas("Carlos"); // Cria uma nova instância da classe 'MusicasPreferidas' com o nome "Guilherme". Esta classe provavelmente é usada para armazenar e gerenciar uma lista de músicas favoritas de um usuário.
        musicasPreferidas.AdicionarMusicaFavorita(musicas[45]); // Chama o método 'AdicionarMusicaFavorita' da instância 'musicasPreferidas', passando a primeira música da lista 'musicas' como argumento. Este método provavelmente adiciona a música à lista de músicas favoritas do usuário.
        musicasPreferidas.AdicionarMusicaFavorita(musicas[65]);
        musicasPreferidas.AdicionarMusicaFavorita(musicas[87]);
        musicasPreferidas.AdicionarMusicaFavorita(musicas[103]);
        musicasPreferidas.AdicionarMusicaFavorita(musicas[134]);
        musicasPreferidas.ExibirMusicasFavoritas(); // Chama o método 'ExibirMusicasFavoritas' da instância 'musicasPreferidas' para exibir a lista de músicas favoritas do usuário no console.

        musicasPreferidas.GerarArquivoJson(); // Chama o método 'GerarArquivoJson' da instância 'musicasPreferidas' para gerar um arquivo JSON contendo as informações das músicas favoritas do usuário. Este método provavelmente serializa a lista de músicas favoritas em formato JSON e salva em um arquivo no sistema.
        musicasPreferidas.GerarDocumentoTxt(); // Chama o método 'GerarDocumentoTxt' da instância 'musicasPreferidas' para gerar um arquivo de texto contendo as informações das músicas favoritas do usuário. Este método provavelmente escreve a lista de músicas favoritas em um formato legível em um arquivo de texto no sistema.
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ocorreu um erro: {ex.Message}");
    }
}