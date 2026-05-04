namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var p4 = new Dsw2026Ej8.Problema4.Problema4();
            Console.WriteLine(p4.CalcularPromedio(8, 6, null));  // 7
            Console.WriteLine(p4.CalcularPromedio(null, null, null));  // 0
            Console.WriteLine(p4.CalcularPromedio(8, -1, 10));  // 9 (ignora el -1)
        }
    }
}
