namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var p2 = new Dsw2026Ej8.Problema2.Problema2();
            string resultado = p2.CrearResumenVenta(456, "Arroz", 3, 200m);
            Console.WriteLine(resultado);
        }
    }
}
