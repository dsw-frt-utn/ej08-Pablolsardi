namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var p5 = new Dsw2026Ej8.Problema5.Problema5();
            var retail = new Dsw2026Ej8.Problema5.RetailSale(1000m);
            var wholesale = new Dsw2026Ej8.Problema5.WholesaleSale(1000m);
            Console.WriteLine(p5.ObtenerImporteFinal(retail));    // 1000
            Console.WriteLine(p5.ObtenerImporteFinal(wholesale)); // 900
        }
    }
}
