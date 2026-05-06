
using System.Text.Json;
namespace ScreenSound_04.Modelos;

internal class MusicasPreferidas
{
    public string? Nome { get; set; }
    public List<Musica>? ListaDeMusicas { get; }

    public MusicasPreferidas (string nome)
    {
        Nome = nome; 
        ListaDeMusicas = new ();
    }

    public void AdicionarMusicasFavoritas(Musica musica)
    {
        ListaDeMusicas!.Add(musica);
    }

    public void ExibirMusicasFavoridas()
    {
        Console.WriteLine($"Essas são as músicas favoritas {Nome}");
        foreach(var musica in ListaDeMusicas!)
        {
            Console.WriteLine($" - {musica.Nome} de {musica.Artista}");
        }
        Console.WriteLine();
    }

    public void GerarArquivoJson()
    {
        string json = JsonSerializer.Serialize(new
        {
            nome = Nome,
            musicas = ListaDeMusicas
        });
        string nomeDoArquivo = $"musicas-favoritas-{Nome}.json";

        File.WriteAllText(nomeDoArquivo, json);
        Console.WriteLine($"O arquivo Json criado com sucesso no {Path.GetFullPath(nomeDoArquivo)}" );
    }

    public void GerarDocumentoTXTComAsMusicasFavoritas()
    {
        string nomeDoArquivo = $"musicas-favoritas-{Nome}.txt";
        using (StreamWriter arquivo = new StreamWriter(nomeDoArquivo))
        {
            arquivo.WriteLine($"Músicas favoritas do {Nome}\n");
            foreach (var musica in ListaDeMusicas!)
            {
                arquivo.WriteLine($"- {musica.Nome} de {musica.Artista}");
            }
        }
        Console.WriteLine("txt gerado com sucesso!");
    }

}
