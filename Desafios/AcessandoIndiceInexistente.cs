
namespace Desafios;

internal class AcessandoIndiceInexistente
{
    private List<int> lista;

    public AcessandoIndiceInexistente()
    {
        lista = new List<int>();
    }

    public void AdicionarItem(int item)
    {
        lista.Add(item);
    }

    public string GetItemNo(int indice)
    {
        try
        {
            return $"{lista[indice]}";
        }
        catch (Exception ex)
        {
            return $"Temos um erro: " + ex.Message;
        }
        
    }
}
