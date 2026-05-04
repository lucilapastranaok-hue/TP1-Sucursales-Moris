namespace tienda
{
    class Program
    {
        static void Main(string[] args)
        {
            Sucursal centro = new Sucursal { Nombre = "Centro" };
            Sucursal norte = new Sucursal { Nombre = "Norte" };

            while (true)
            {
                Console.Clear();

                int opSucursal;
                do
                {
                    Console.WriteLine("Seleccione sucursal:");
                    Console.WriteLine("1 - Centro");
                    Console.WriteLine("2 - Norte");
                } while (!int.TryParse(Console.ReadLine(), out opSucursal) || (opSucursal != 1 && opSucursal != 2));

                Sucursal sucursal = opSucursal == 1 ? centro : norte;

                int opcion;

                do
                {
                    Console.Clear();
                    Console.WriteLine($"Sucursal actual: {sucursal.Nombre}");

                    Console.WriteLine("\nSeleccione acción:");
                    Console.WriteLine("1 - Agregar producto");
                    Console.WriteLine("2 - Listar productos");
                    Console.WriteLine("3 - Vender producto");
                    Console.WriteLine("0 - Cambiar sucursal");

                    while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 0 || opcion > 3)
                    {
                        Console.WriteLine("Opción inválida:");
                    }

                    Console.Clear();
                    Console.WriteLine($"Sucursal actual: {sucursal.Nombre}");

                    switch (opcion)
                    {
                        case 1:
                            AgregarProducto(sucursal);
                            break;

                        case 2:
                            sucursal.ListarProductos();
                            break;

                        case 3:
                            sucursal.RegistrarVenta();
                            break;
                    }

                    if (opcion != 0)
                    {
                        Console.WriteLine("\nPresione una tecla para continuar...");
                        Console.ReadKey();
                    }

                } while (opcion != 0);
            }
        }

        static void AgregarProducto(Sucursal sucursal)
        {
            int tipo;

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Sucursal actual: {sucursal.Nombre}");
                Console.WriteLine("Seleccione tipo de producto:");
                Console.WriteLine("1 - Televisor");
                Console.WriteLine("2 - Heladera");
                Console.WriteLine("3 - Lavarropas");

                string input = Console.ReadLine() ?? "";

                if (!int.TryParse(input, out tipo) || tipo < 1 || tipo > 3)
                {
                    Console.WriteLine("\nOpción inválida o producto no disponible.");
                    Console.WriteLine("1 - Intentar nuevamente");
                    Console.WriteLine("2 - Volver al menú");

                    string opcion = Console.ReadLine() ?? "";

                    if (opcion == "2")
                    {
                        return;
                    }

                    continue;
                }

                break;
            }

            Producto p = null;

            if (tipo == 1) p = new Televisores();
            else if (tipo == 2) p = new Heladeras();
            else if (tipo == 3) p = new Lavarropas();

            if (p == null)
            {
                Console.WriteLine("Tipo inválido");
                return;
            }

            int codigo;
            Console.Write("Código: ");
            while (!int.TryParse(Console.ReadLine(), out codigo) || codigo <= 0)
            {
                Console.WriteLine("Código inválido:");
            }
            p.Codigo = codigo;

            string nombre;
            do
            {
                Console.Write("Nombre: ");
                nombre = Console.ReadLine() ?? "";
            } while (string.IsNullOrWhiteSpace(nombre));
            p.Nombre = nombre;

            double precio;
            Console.Write("Precio: ");
            while (!double.TryParse(Console.ReadLine(), out precio) || precio <= 0)
            {
                Console.WriteLine("Precio inválido:");
            }
            p.Precio = precio;

            int stock;
            Console.Write("Stock: ");
            while (!int.TryParse(Console.ReadLine(), out stock) || stock < 0)
            {
                Console.WriteLine("Stock inválido:");
            }
            p.StockDisponible = stock;

            if (p is Televisores tv)
            {
                int pulgadas;
                Console.Write("Pulgadas: ");
                while (!int.TryParse(Console.ReadLine(), out pulgadas) || pulgadas <= 0)
                {
                    Console.WriteLine("Valor inválido:");
                }
                tv.Pulgadas = pulgadas;

                string tipoPantalla;
                do
                {
                    Console.Write("Tipo pantalla (LED/LCD/OLED): ");
                    tipoPantalla = Console.ReadLine() ?? "";
                } while (!Array.Exists(Tipos.TiposPantalla, t => t.Equals(tipoPantalla, StringComparison.OrdinalIgnoreCase)));

                tv.TipoPantalla = tipoPantalla;
            }
            else if (p is Heladeras h)
            {
                int capacidad;
                Console.Write("Capacidad (L): ");
                while (!int.TryParse(Console.ReadLine(), out capacidad) || capacidad <= 0)
                {
                    Console.WriteLine("Valor inválido:");
                }
                h.CapacidadL = capacidad;

                string tipoHeladera;
                do
                {
                    Console.Write("Tipo (Freezer/NoFrost): ");
                    tipoHeladera = Console.ReadLine() ?? "";
                } while (!Array.Exists(Tipos.TiposHeladera, t => t.Equals(tipoHeladera, StringComparison.OrdinalIgnoreCase)));

                h.Tipo = tipoHeladera;
            }
            else if (p is Lavarropas l)
            {
                int carga;
                Console.Write("Carga (kg): ");
                while (!int.TryParse(Console.ReadLine(), out carga) || carga <= 0)
                {
                    Console.WriteLine("Valor inválido:");
                }
                l.Carga = carga;

                string tipoLavarropas;
                do
                {
                    Console.Write("Tipo (Automatico/SemiAutomatico): ");
                    tipoLavarropas = Console.ReadLine() ?? "";
                } while (!Array.Exists(Tipos.TiposLavarropas, t => t.Equals(tipoLavarropas, StringComparison.OrdinalIgnoreCase)));

                l.Tipo = tipoLavarropas;
            }

            sucursal.AgregarProducto(p);

            Console.WriteLine("Producto agregado con éxito!");
        }
    }
}