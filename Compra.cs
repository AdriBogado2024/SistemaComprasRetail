class Compra
{
    public string Producto { get; set; }
    public string Proveedor { get; set; }
    public int Cantidad { get; set; }

    public Compra(string producto, string proveedor, int cantidad)
    {
        Producto = producto;
        Proveedor = proveedor;
        Cantidad = cantidad;
    }
}
