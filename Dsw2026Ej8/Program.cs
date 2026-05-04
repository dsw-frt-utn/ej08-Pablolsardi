namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var p6 = new Dsw2026Ej8.Problema6.Problema6();
            Console.WriteLine(p6.NormalizarCodigoProducto(" ab 123 x ")); // AB-123-X
            Console.WriteLine(p6.NormalizarCodigoProducto(null));          // SIN-CODIGO
            Console.WriteLine(p6.NormalizarCodigoProducto("   "));         // SIN-CODIGO
        }
    }
}
