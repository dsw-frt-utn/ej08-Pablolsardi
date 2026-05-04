namespace Dsw2026Ej8.Problema3
{
    public class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            // Copia del valor: modificarla no afecta al original
            int copia = originalValue;
            copia++;

            // Copia de referencia: apunta al mismo objeto
            Product productoCopia = product;
            productoCopia.SetDescripcion("Descripcion modificada");

            return $"{originalValue}-{copia}-{product.Descripcion}";
        }
    }
}