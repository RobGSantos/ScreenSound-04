
using System.Text.Json;
using ScreenSound_04.Modelos;
using ScreenSound_04.Filtros;

using HttpClient client = new();

try
{
    string resposta = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");

    var musicas = JsonSerializer.Deserialize<List<Musica>>(resposta)!;

    //foreach (var musica in musicas)
    //{
    //    musica.ExibirDetalhesDaMusica();
    //}


    LinqFilter.FiltrarTonalidadeDasMusicais(musicas, "C#");

    //LinqFilter.FiltrarTodosOsGenerosMusicais(musicas);    
    //LinqOrder.ExibirListaDeArtistasOrdenado(musicas);
    //LinqFilter.FiltrarArtistasPorGeneroMusical(musicas, "pop");
    //LinqFilter.FiltrarAsMusicasDeUmArtista(musicas, "Taylor Swift");
    //LinqFilter.FiltrarMusicasPorAno(musicas, 2012);

    //var musicasPreferidasDoDaniel = new MusicasPreferidas("Daniel");
    //musicasPreferidasDoDaniel.AdicionarMusicasFavoritas(musicas[1]);
    //musicasPreferidasDoDaniel.AdicionarMusicasFavoritas(musicas[377]);
    //musicasPreferidasDoDaniel.AdicionarMusicasFavoritas(musicas[4]);
    //musicasPreferidasDoDaniel.AdicionarMusicasFavoritas(musicas[6]);
    //musicasPreferidasDoDaniel.AdicionarMusicasFavoritas(musicas[1467]);

    //musicasPreferidasDoDaniel.ExibirMusicasFavoridas();

    //var musicasPreferidasDaEmilly = new MusicasPreferidas("Emilly");
    //musicasPreferidasDaEmilly.AdicionarMusicasFavoritas(musicas[500]);
    //musicasPreferidasDaEmilly.AdicionarMusicasFavoritas(musicas[637]);
    //musicasPreferidasDaEmilly.AdicionarMusicasFavoritas(musicas[428]);
    //musicasPreferidasDaEmilly.AdicionarMusicasFavoritas(musicas[13]);
    //musicasPreferidasDaEmilly.AdicionarMusicasFavoritas(musicas[71]);

    //musicasPreferidasDaEmilly.ExibirMusicasFavoridas();

    //musicasPreferidasDaEmilly.GerarArquivoJson();
    //musicasPreferidasDaEmilly.GerarDocumentoTXTComAsMusicasFavoritas();

}
catch (Exception ex)
{
    Console.WriteLine($"Temos um problema: {ex}");
}


