namespace Dsw2026Ej8.Problema3
{
    public class Product
    {
        public string Descripcion { get; private set; }

        public Product(string descripcion)
        {
            Descripcion = descripcion;
        }

        public void SetDescripcion(string nuevaDescripcion)
        {
            Descripcion = nuevaDescripcion;
        }
    }
}