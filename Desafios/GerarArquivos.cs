
using System.Collections.Generic;
using System.Text.Json;

namespace Desafios;

internal class GerarArquivos()
{
    private List<string>? TextoDoArquivoTXT { get; set; }
    public List<Dictionary<string, string>> TextoDoArquivoJson { get; } = new();
    private string? TipoDoArquivo { get; set; }
    private string? NomeDoArquivo { get; set; }
    private List<string>? TiposSuportados { get; set; } = ["TXT", "JSON"];

    public void AdicionarTextoTXT(string? textoParaOArquivo)
    {
        TextoDoArquivoTXT ??= [];

        TextoDoArquivoTXT.Add(textoParaOArquivo!);
    }
    public void AdicionarTextoJson(Dictionary<string, string> registro)
    {
        TextoDoArquivoJson.AddRange(registro);
    }

    public void EscolherTipoDoArqivo(string tipoDoArquivo = "TXT")
    {
        TiposSuportados ??= ["TXT"];;

        if (TiposSuportados.Contains(tipoDoArquivo))
            TipoDoArquivo = tipoDoArquivo is null ? TiposSuportados[0] : tipoDoArquivo;

        else throw new Exception($"'{tipoDoArquivo}' não é um tipo de arquivo suportado");
    }

    public void NomearArquivo(string nomeArquivo)
    {

        nomeArquivo ??= "Arquivo" + DateTime.Now;

        NomeDoArquivo = nomeArquivo;
    }

    public void GerarArquivo()
    {

        switch (TipoDoArquivo)
        {
            case "TXT":
                GerarArquivoTxt();
                break;

            case "JSON":
                GerarArquivoJson();
                break;
            default: 
                Console.WriteLine($"'{TipoDoArquivo}' não é um tipo de arquivo aceito. Arqivo não gerado!");
                break;

        }
    }

    private void GerarArquivoTxt()
    {
        if(TextoDoArquivoTXT!.Count == 0)
        {
            Console.WriteLine("Texto vazio, arquivo não gerado");
            return;
        }

        NomeDoArquivo ??= TextoDoArquivoTXT![0] is null ? "Arquivo" : TextoDoArquivoTXT[0];
        
        try
        {
            using StreamWriter arquivo = new(NomeDoArquivo);
            foreach (var texto in TextoDoArquivoTXT!)
            {
                arquivo.WriteLine(texto);
            }
            Console.WriteLine("Arquivo gerado com sucesso!");
        } catch (Exception ex)
        {
            Console.WriteLine("Temos um erro: " + ex.Message);
        }

    }

    private void GerarArquivoJson()
    {
        if(TextoDoArquivoJson.Count == 0)
        {
            Console.WriteLine("Texto vazio, arquivo não será gerado");
            return;
        }

        string json = JsonSerializer.Serialize(TextoDoArquivoJson);
        
        NomeDoArquivo ??= "Arquivo " + DateTime.Now;

        File.WriteAllText(NomeDoArquivo, json);
        Console.WriteLine("Arquivo Json gerado com sucesso");
    }

}