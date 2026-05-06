
namespace Desafios;
internal class AcessandoApi
{
    public static void Executar(string endPointLink)
    {
        try
        {
            
            using (HttpClient client = new HttpClient())
            {
                string resposta = client.GetStringAsync(endPointLink).GetAwaiter().GetResult() ;
                Console.WriteLine(resposta);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

