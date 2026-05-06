
namespace Desafios
{
    internal class ControleDeErro
    {
        public static void DivisaoDeInteiros(int a, int b)
        {
            try
            {
                decimal c = a / b;
                Console.WriteLine($"{a / b}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Temos o erro:" + ex.Message);
            }
        }
    }
}
