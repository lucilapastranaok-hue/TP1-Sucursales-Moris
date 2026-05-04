namespace tienda
{
    public class Sucursal
    {
        public string Nombre { get; set; } = "";
        public List<Producto> Productos { get; set; } = new List<Producto>();

        public void AgregarProducto(Producto p)
        {
            Productos.Add(p);
        }

        public void ListarProductos()
        {
            Console.WriteLine($"Productos en sucursal {Nombre} ");

            foreach (var p in Productos)
            {
                p.Mostrar();
            }
        }

        public void RegistrarVenta()
        {
            int codigo;

            while (true)
            {
                Console.Write("Ingrese código del producto: ");

                if (!int.TryParse(Console.ReadLine(), out codigo) || codigo <= 0)
                {
                    Console.WriteLine("Código inválido.");
                }
                else
                {
                    Producto producto = Productos.Find(p => p.Codigo == codigo);

                    if (producto == null)
                    {
                        Console.WriteLine("Producto no encontrado.");
                        Console.ReadKey();
                        Console.Clear();
                        return;
                    }
                    else
                    {
                        int cantidad;
                        Console.Write("Cantidad a vender: ");
                        while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
                        {
                            Console.WriteLine("Cantidad inválida");
                        }

                        if (producto.StockDisponible < cantidad)
                        {
                            Console.WriteLine("Stock insuficiente");
                            Console.ReadKey();
                            Console.Clear();
                            return;
                        }

                        producto.StockDisponible -= cantidad;

                        double total = producto.CalcularPrecioFinal() * cantidad;

                        Console.WriteLine("Venta realizada con éxito.");
                        Console.WriteLine($"Total: ${total}");
                        Console.WriteLine($"Stock restante: {producto.StockDisponible}");
                        Console.ReadKey();
                        Console.Clear();
                        return;
                    }
                }

                Console.WriteLine("\n1 - Intentar nuevamente");
                Console.WriteLine("2 - Volver al menú");

                string opcion = Console.ReadLine() ?? "";

                if (opcion == "2")
                {
                    Console.Clear();
                    return;
                }

                Console.Clear();
            }
        }
    }
}