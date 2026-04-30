namespace tienda
{
    public class Sucursal
    {
        public string Nombre { get; set; }
        public List<Producto> Productos { get; set; } = new List<Producto>();

        public void AgregarProducto(Producto p)
        {
            if (Productos.Exists(prod => prod.Codigo == p.Codigo))
            {
                Console.WriteLine("Ya existe un producto con ese código.");
                return;
            }

            Productos.Add(p);
        }

        public void ListarProductos()
        {
            if (Productos.Count == 0)
            {
                Console.WriteLine("No hay productos cargados.");
                return;
            }

            Console.WriteLine($"Productos en sucursal {Nombre} ");

            foreach (var p in Productos)
            {
                p.Mostrar();
            }
        }

        public void RegistrarVenta()
        {
            int codigo;
            Console.Write("Ingrese código del producto: ");
            while (!int.TryParse(Console.ReadLine(), out codigo) || codigo <= 0)
            {
                Console.WriteLine("Código inválido");
            }

            Producto producto = Productos.Find(p => p.Codigo == codigo);

            if (producto == null)
            {
                Console.WriteLine("Producto no encontrado");
                return;
            }

            int cantidad;
            Console.Write("Cantidad a vender: ");
            while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
            {
                Console.WriteLine("Cantidad inválida");
            }

            if (producto.StockDisponible < cantidad)
            {
                Console.WriteLine("Stock insuficiente");
                return;
            }

            producto.StockDisponible -= cantidad;

            double total = producto.CalcularPrecioFinal() * cantidad;

            Console.WriteLine("Venta realizada con éxito.");
            Console.WriteLine($"Total: ${total}");
            Console.WriteLine($"Stock restante: {producto.StockDisponible}");
        }
    }
}