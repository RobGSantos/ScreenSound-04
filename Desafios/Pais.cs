
using System.Text.Json.Serialization;

namespace Desafios;

internal class Pais : IDetalhavel
{
    [JsonPropertyName("nome")]
    public string? Nome { get; set; }

    [JsonPropertyName("capital")]
    public string? Capital { get; set; }

    [JsonPropertyName("populacao")]
    public long Populacao { get; set; }

    [JsonPropertyName("continente")]
    public string? Continente { get; set; }

    [JsonPropertyName("idioma")]
    public string? Idioma { get; set; }

    public void Detalhes()
    {
        Console.WriteLine("\n" + Nome);
        Console.WriteLine(Capital);
        Console.WriteLine(Populacao);
        Console.WriteLine(Continente);
        Console.WriteLine(Idioma);
    }
}
