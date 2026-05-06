
namespace Desafios;

internal class DadosPessoais
{
    public Dictionary<string, string> Dados { get; set; } = [];

    public void IncuirDados(string chave, string valor)
    {
        if (string.IsNullOrEmpty(chave) || string.IsNullOrEmpty(valor))
        {
            Console.WriteLine("Chave ou valor não válido");
            return;
        }

        Dados.Add(chave, valor);
    }
}
