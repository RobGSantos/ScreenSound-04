
using System.Text.Json.Serialization;

namespace Desafios;

internal class Filme : IDetalhavel
{
    [JsonPropertyName("id")]
    public string? Identificacao { get; set; }

    [JsonPropertyName("rank")]
    public string? Ranking { get; set; }

    [JsonPropertyName("title")]
    public string? Titulo { get; set; }

    [JsonPropertyName("fullTitle")]
    public string? TituloCompleto { get; set; }

    [JsonPropertyName("year")]
    public string? Ano { get; set; }

    [JsonPropertyName("image")]
    public string? ImagemLink { get; set; }

    [JsonPropertyName("crew")]
    public string? ElencoLista { get; set; }

    [JsonPropertyName("imDbRating")]
    public string? NotaImDb { get; set; }

    [JsonPropertyName("imDbRatingCount")]
    public string? QuantidadeDeAvaliacoesImDb { get; set; }


    public void Detalhes()
    {
        Console.WriteLine("\n" + Identificacao.Trim());
        Console.WriteLine(Ranking.Trim());
        Console.WriteLine(Titulo.Trim());
        Console.WriteLine(TituloCompleto.Trim());
        Console.WriteLine(Ano.Trim());
        Console.WriteLine(ImagemLink.Trim());
        Console.WriteLine(ElencoLista.Trim());
        Console.WriteLine(NotaImDb.Trim());
        Console.WriteLine(QuantidadeDeAvaliacoesImDb.Trim() + "\n");

    }
}
