class Producto
{
    public string Nombre { get; set; }
    public double Costo { get; set; }
    public int Stock { get; set; }

    public Producto(string nombre, double costo)
    {
        Nombre = nombre;
        Costo = costo;
        Stock = 0;
    }
}

