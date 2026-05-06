
using ScreenSound_04.Modelos;

namespace ScreenSound_04.Filtros;

internal class LinqOrder
{
    public static void ExibirListaDeArtistasOrdenado(List<Musica> musicas)
    {
        var artistasOrdenados = musicas
            .Select(musica => musica.Artista)
            .Distinct()
            .OrderBy(musica => musica)
            .ToList();
        Console.WriteLine("Lista de Artistas ordenada");
        foreach (var artista in artistasOrdenados)
        {
            Console.WriteLine($"- {artista}");
        }
    }
}
