
using ScreenSound_04.Modelos;
using System.Runtime.CompilerServices;
namespace ScreenSound_04.Filtros;

internal class LinqFilter
{
    //Exibir todos os genêros musicais
    
    public static void FiltrarTodosOsGenerosMusicais(List<Musica> musicas) 
    {
        var todosOsGenerosMusicais = musicas
            .Select(genero => genero.Genero)
            .Distinct()
            .OrderBy(genero => genero)
            .ToList();

        foreach(var genero in todosOsGenerosMusicais)
        {
            Console.WriteLine($"- {genero}");
        }
    }
    public static void FiltrarTonalidadeDasMusicais(List<Musica> musicas, string tonalidade)
    {
        var tonalidadeDasMusicas = musicas
            .Select(musica => new
            {
                musica.Nome,
                musica.Tonalidade
            })
            .Where(musica => musica.Tonalidade.Equals(tonalidade, StringComparison.OrdinalIgnoreCase))
            .Distinct()
            .OrderBy(musica => musica.Nome)
            .ToList();
        Console.WriteLine($"Exibindo as musicas com tonalidade >>> {tonalidade}");
        foreach (var musica in tonalidadeDasMusicas)
        {
            Console.WriteLine($"- `{musica.Nome}´ : {musica.Tonalidade}\n");
        }
    }

    public static void FiltrarArtistasPorGeneroMusical(List<Musica> musicas, string genero)
    {
        var artistasPorGeneroMusical = musicas
            .Where(m => m.Genero!.Contains(genero))   
            .Select(m => m.Artista)                   
            .Distinct()                              
            .OrderBy(artista => artista)
            .ToList();
        Console.WriteLine($"Exibindo os artistas do genêro >>> {genero}");
        foreach(var artista in artistasPorGeneroMusical)
        {
            Console.WriteLine($"- {artista}");
        }
    }

    public static void FiltrarAsMusicasDeUmArtista(List<Musica> musicas, string nomeDoArtista)
    {
        var todasAsMusicasDeUmArtista = musicas
            .Where(musica => musica.Artista!.Equals(nomeDoArtista))
            .Select(musica => musica.Nome)
            .Distinct()
            .OrderBy(musica => musica)
            .ToList();
        Console.WriteLine($"Exibindo todos as músicas do artista >>> {nomeDoArtista}");
        foreach( var artista in todasAsMusicasDeUmArtista)
        {
            Console.WriteLine($"- {artista}");
        }
    }

    public static void FiltrarMusicasPorAno(List<Musica> musicas, int ano)
    {
        var musicasPorAno = musicas
            .Where(musica => int.Parse(musica.AnoString!) == ano)
            .Select(musica => musica.Nome)
            .Distinct()
            .OrderBy(musica => musica)
            .ToList();

        Console.WriteLine($"Exibindo todas as músicas lançadas no ano >>> {ano}");
        foreach(var musica in musicasPorAno)
        {
            Console.WriteLine($"- {musica}");
        }
    }

}
