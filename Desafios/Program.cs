
using Desafios;

internal class Program
{
    private static void Main(string[] args)
    {
        //AcessandoApi.Executar("https://www.cheapshark.com/api/1.0/deals");

        //ControleDeErro.DivisaoDeInteiros(1, 0);

        //AcessandoIndiceInexistente a = new();

        //a.AdicionarItem(1);
        //a.AdicionarItem(2);
        //a.AdicionarItem(3);

        //Console.WriteLine(a.GetItemNo(3));


        //Console.WriteLine("Filmes:");
        //string url = "https://raw.githubusercontent.com/ArthurOcFernandes/Exerc-cios-C-/curso-4-aula-2/Jsons/TopMovies.json";
        //JsonDesserializado.Detalhar<Filme>(url);

        //Console.WriteLine("Paises:");
        //url = "https://raw.githubusercontent.com/ArthurOcFernandes/Exerc-cios-C-/curso-4-aula-2/Jsons/Paises.json";
        //JsonDesserializado.Detalhar<Pais>(url);

        Console.WriteLine("Carros:");
        string url = "https://raw.githubusercontent.com/ArthurOcFernandes/Exerc-cios-C-/curso-4-aula-2/Jsons/Carros.json";
        JsonDesserializado.Detalhar<Carro>(url);

        //Console.WriteLine("Detalhar:");
        //url = "https://raw.githubusercontent.com/ArthurOcFernandes/Exerc-cios-C-/curso-4-aula-2/Jsons/Livros.json";
        //JsonDesserializado.Detalhar<Livro>(url);


        //string numeroPersonagemGOT = "1000";
        //string url = $"https://www.anapioficeandfire.com/api/characters/{numeroPersonagemGOT}";
        //JsonDesserializado.Detalhar<PersonagemGOT>(url);

        //GerarArquivos arquivo = new();
        //DadosPessoais ana = new();
        //DadosPessoais carlos = new();

        //ana.IncuirDados("nome", "ana");
        //ana.IncuirDados("idade", "27");
        //ana.IncuirDados("cargo", "assessora");

        //ana.IncuirDados("nome", "carlos");
        //ana.IncuirDados("idade", "35");
        //ana.IncuirDados("cargo", "diretor");

        //arquivo.AdicionarTextoJson(ana.Dados);
        //arquivo.AdicionarTextoJson(carlos.Dados);
        //arquivo.NomearArquivo("Exercício 01");
        //arquivo.EscolherTipoDoArqivo("JSON");
        //arquivo.GerarArquivo();
    }
}