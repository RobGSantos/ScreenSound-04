
using System.Text.Json.Serialization;

namespace Desafios;

internal class Livro : IDetalhavel
{
    [JsonPropertyName("titulo")]
    public string? Titulo { get; set; }

    [JsonPropertyName("autor")]
    public string? Autor { get; set; }

    [JsonPropertyName("ano_publicacao")]
    public int AnoDaPublicação { get; set; }

    [JsonPropertyName("genero")]
    public string? Genero { get; set; }

    [JsonPropertyName("paginas")]
    public int QtdPaginas { get; set; }

    [JsonPropertyName("editora")]
    public string? Editora { get; set; }

    public void Detalhes()
    {
        Console.WriteLine($"{Titulo} de {Autor} tem {QtdPaginas} páginas. A obra do gênero {Genero} foi lançada em {AnoDaPublicação} pela editora {Editora}.\n");
    }
}
