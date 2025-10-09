using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ElectromarketApp
{
    
    public class Producto
    {
        public string Codigo { get; }
        public string Nombre { get; private set; }
        public decimal Precio { get; private set; }   
        public int Stock { get; private set; }          

        public Producto(string codigo, string nombre, decimal precio, int stock)
        {
            if (string.IsNullOrWhiteSpace(codigo)) throw new ArgumentException("Código requerido");
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre requerido");
            if (precio < 0) throw new ArgumentException("El precio no puede ser negativo");
            if (stock < 0) throw new ArgumentException("El stock no puede ser negativo");

            Codigo = codigo.Trim();
            Nombre = nombre.Trim();
            Precio = precio;
            Stock = stock;
        }

        public void AjustarStock(int delta)
        {
            
            int nuevo = Stock + delta;
            if (nuevo < 0) throw new InvalidOperationException("El ajuste dejaría el stock en negativo");
            Stock = nuevo;
        }

        public void ActualizarNombre(string nombre) => Nombre = string.IsNullOrWhiteSpace(nombre) ? Nombre : nombre.Trim();
        public void ActualizarPrecio(decimal precio)
        {
            if (precio < 0) throw new ArgumentException("El precio no puede ser negativo");
            Precio = precio;
        }

        public override string ToString()
            => $"{Codigo} | {Nombre} | {Precio.ToString("0.00", CultureInfo.InvariantCulture)} | {Stock}";
    }

    
    public class InventarioService
    {
        private readonly List<Producto> _productos = new(); 

        public bool ExisteCodigo(string codigo)
            => _productos.Any(p => string.Equals(p.Codigo, codigo, StringComparison.OrdinalIgnoreCase));

        public void Agregar(Producto p)
        {
            if (ExisteCodigo(p.Codigo))
                throw new InvalidOperationException("Código duplicado");
            _productos.Add(p);
        }

        public bool EliminarPorCodigo(string codigo)
        {
            var prod = BuscarPorCodigo(codigo);
            if (prod == null) return false;
            _productos.Remove(prod);
            return true;
        }

        public Producto? BuscarPorCodigo(string codigo)
            => _productos.FirstOrDefault(p => string.Equals(p.Codigo, codigo, StringComparison.OrdinalIgnoreCase));

        public List<Producto> BuscarPorNombreParcial(string criterio)
        {
            if (string.IsNullOrWhiteSpace(criterio)) return new List<Producto>();
            string c = criterio.Trim();
            
            return _productos
                .Where(p => p.Nombre.Contains(c, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Nombre, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public List<Producto> ListarTodos()
            => _productos
                .OrderBy(p => p.Codigo, StringComparer.OrdinalIgnoreCase)
                .ToList();
    }

    
    public static class Input
    {
        public static string LeerNoVacio(string etiqueta)
        {
            while (true)
            {
                Console.Write($"{etiqueta}: ");
                string? s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                Console.WriteLine("Valor requerido. Intenta otra vez.");
            }
        }

        public static decimal LeerDecimalNoNegativo(string etiqueta)
        {
            while (true)
            {
                Console.Write($"{etiqueta} (>= 0): ");
                string? s = Console.ReadLine();
                if (s != null)
                {
                    
                    s = s.Replace(',', '.');
                    if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var val) && val >= 0)
                        return val;
                }
                Console.WriteLine("Número inválido. Intenta otra vez.");
            }
        }

        public static int LeerEnteroNoNegativo(string etiqueta)
        {
            while (true)
            {
                Console.Write($"{etiqueta} (entero >= 0): ");
                string? s = Console.ReadLine();
                if (int.TryParse(s, out var val) && val >= 0) return val;
                Console.WriteLine("Entero inválido. Intenta otra vez.");
            }
        }

        public static int LeerDeltaEntero(string etiqueta)
        {
            while (true)
            {
                Console.Write($"{etiqueta} (puede ser negativo): ");
                string? s = Console.ReadLine();
                if (int.TryParse(s, out var val)) return val;
                Console.WriteLine("Entero inválido. Intenta otra vez.");
            }
        }

        public static bool Confirmar(string pregunta)
        {
            while (true)
            {
                Console.Write($"{pregunta} (s/n): ");
                string? s = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(s)) continue;
                s = s.Trim().ToLowerInvariant();
                if (s is "s" or "si" or "sí") return true;
                if (s is "n" or "no") return false;
            }
        }
    }

    
    public static class Consola
    {
        public static void MostrarMenu()
        {
            Console.WriteLine("\n====== Electromarket - Gestión de Inventario ======");
            Console.WriteLine("1) Agregar producto");
            Console.WriteLine("2) Ajustar stock (suma/resta)");
            Console.WriteLine("3) Eliminar producto");
            Console.WriteLine("4) Lista de productos en inventario");
            Console.WriteLine("5) Buscar por nombre");
            Console.WriteLine("6) Buscar por código");
            Console.WriteLine("s) Salir");
            Console.Write("Seleccione una opción: ");
        }

        public static void ImprimirTabla(IEnumerable<Producto> productos)
        {
            Console.WriteLine("\n{0,-10} | {1,-20} | {2,10} | {3,6}", "Código", "Nombre", "Precio", "Stock");
            Console.WriteLine("---------------------------------------------------------------------");

            foreach (var p in productos)
                Console.WriteLine("{0,-10} | {1,-20} | {2,10:0.00} | {3,6}", p.Codigo, p.Nombre, p.Precio, p.Stock);
        }
    }

    
    internal class Program
    {
        private static void Main()
        {
            var inventario = new InventarioService();

            
            inventario.Agregar(new Producto("1", "Cable HDMI 2m", 2000, 15));
            inventario.Agregar(new Producto("2", "Adaptador USB-C", 3000, 30));
            inventario.Agregar(new Producto("3", "Teclado", 5000, 8));

            bool salir = false;
            do
            {
                Consola.MostrarMenu();
                string? op = Console.ReadLine();
                Console.WriteLine();

                switch (op)
                {
                    case "1": 
                        try
                        {
                            string codigo = Input.LeerNoVacio("Código");
                            string nombre = Input.LeerNoVacio("Nombre");
                            decimal precio = Input.LeerDecimalNoNegativo("Precio");
                            int stock = Input.LeerEnteroNoNegativo("Stock");

                            Console.WriteLine($"\nResumen: {codigo}        |     {nombre}       |    {precio:0.00}   |     {stock}");
                            if (!Input.Confirmar("¿Confirmar alta?")) break;

                            inventario.Agregar(new Producto(codigo,        nombre,       precio,      stock));
                            Console.WriteLine("Producto agregado correctamente.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;

                    case "2": 
                        try
                        {
                            string codAj = Input.LeerNoVacio("Código a ajustar");
                            var prod = inventario.BuscarPorCodigo(codAj);
                            if (prod == null)
                            {
                                Console.WriteLine("No existe un producto con ese código.");
                                break;
                            }

                            Console.WriteLine($"Actual: {prod}");
                            int delta = Input.LeerDeltaEntero("Delta de stock (+ para sumar, - para restar)");

                            
                            if (prod.Stock + delta < 0)
                            {
                                Console.WriteLine("El ajuste dejaría el stock negativo. Operación cancelada.");
                                break;
                            }

                            if (!Input.Confirmar($"¿Confirmar ajuste de {delta} unidades?")) break;

                            prod.AjustarStock(delta);
                            Console.WriteLine("Stock ajustado. Nuevo estado:");
                            Console.WriteLine(prod);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;

                    case "3": 
                        {
                            string codElim = Input.LeerNoVacio("Código a eliminar");
                            var prod = inventario.BuscarPorCodigo(codElim);
                            if (prod == null)
                            {
                                Console.WriteLine("No existe un producto con ese código.");
                                break;
                            }

                            Console.WriteLine($"A eliminar: {prod}");
                            if (!Input.Confirmar("¿Confirmar eliminación?")) break;

                            bool ok = inventario.EliminarPorCodigo(codElim);
                            Console.WriteLine(ok ? "Eliminado." : "No se pudo eliminar.");
                        }
                        break;

                    case "4": 
                        {
                            var todos = inventario.ListarTodos();
                            if (todos.Count == 0) Console.WriteLine("No hay productos.");
                            else Consola.ImprimirTabla(todos);
                        }
                        break;

                    case "5": 
                        {
                            string criterio = Input.LeerNoVacio("Ingrese parte del nombre que desea buscar");
                            var matches = inventario.BuscarPorNombreParcial(criterio);
                            if (matches.Count == 0) Console.WriteLine("Sin coincidencias.");
                            else Consola.ImprimirTabla(matches);
                        }
                        break;

                    case "6": 
                        {
                            string codigo = Input.LeerNoVacio("Código a buscar");
                            var prod = inventario.BuscarPorCodigo(codigo);
                            Console.WriteLine(prod == null ? "No encontrado." : prod.ToString());
                        }
                        break;

                    case "s":
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            } while (!salir);

            Console.WriteLine("Gracias por ingresar a la app Electromarket. ¡Nos vemos pronto!");
        }
    }
}
