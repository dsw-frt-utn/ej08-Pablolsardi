namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var p3 = new Dsw2026Ej8.Problema3.Problema3();
            var producto = new Dsw2026Ej8.Problema3.Product("Descripcion original");
            string resultado = p3.CompararCopias(5, producto);
            Console.WriteLine(resultado);
        }
    }
}
