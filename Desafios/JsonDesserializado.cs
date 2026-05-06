

using System.Text.Json;

namespace Desafios;

internal class JsonDesserializado
{
    public static void Detalhar<T>(string endPointLink) where T : IDetalhavel
    {   
        
        using HttpClient client = new();

        try
        {
            string resposta = client.GetStringAsync(endPointLink).GetAwaiter().GetResult();

            JsonElement root = JsonSerializer.Deserialize<JsonElement>(resposta);

            if (root.ValueKind == JsonValueKind.Array)
            {
                var registros = JsonSerializer.Deserialize<List<T>>(resposta)!;

                foreach (var registro in registros)
                {
                    registro.Detalhes();
                }
            }
            else
            {
                var registro = JsonSerializer.Deserialize<T>(resposta)!;
                registro.Detalhes();
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Temos um problema: {ex}");
        }
    }
}
