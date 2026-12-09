// Proyecto: Inventario de Supermercado
// Estudiante: Mariluz Ventura Paniagua - A00124480
// Aplicacion de consola en C# (.NET 10 + Npgsql)

using System.Globalization;
using Npgsql;

class Program
{
    // Cambia la contrasena por la de tu PostgreSQL
    const string Conexion =
        "Host=localhost;Port=5432;Database=inventario_supermercado;Username=postgres;Password=1234";

    static void Main()
    {
        string opcion;
        do
        {
            Console.WriteLine();
            Console.WriteLine("===== INVENTARIO DE SUPERMERCADO =====");
            Console.WriteLine("1. Listar productos");
            Console.WriteLine("2. Buscar productos por nombre o categoria");
            Console.WriteLine("3. Ver movimientos (JOIN)");
            Console.WriteLine("4. Estadisticas por categoria");
            Console.WriteLine("5. Agregar producto");
            Console.WriteLine("6. Actualizar precio y stock de un producto");
            Console.WriteLine("7. Eliminar producto");
            Console.WriteLine("0. Salir");
            Console.Write("Elige una opcion: ");
            opcion = Console.ReadLine()?.Trim() ?? "";

            try
            {
                switch (opcion)
                {
                    case "1": ListarProductos(); break;
                    case "2": BuscarProductos(); break;
                    case "3": VerMovimientos(); break;
                    case "4": Estadisticas(); break;
                    case "5": AgregarProducto(); break;
                    case "6": ActualizarProducto(); break;
                    case "7": EliminarProducto(); break;
                    case "0": Console.WriteLine("Hasta luego."); break;
                    default: Console.WriteLine("Opcion invalida. Intenta de nuevo."); break;
                }
            }
            catch (PostgresException ex)
            {
                // Errores que devuelve PostgreSQL (restricciones, etc.)
                Console.WriteLine("Error de base de datos: " + TraducirError(ex));
            }
            catch (NpgsqlException ex)
            {
                // Errores de conexion (servidor apagado, contrasena incorrecta...)
                Console.WriteLine("No se pudo conectar a la base de datos: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inesperado: " + ex.Message);
            }
        } while (opcion != "0");
    }

    // ---------- 1. Listar registros de la tabla principal ----------
    static void ListarProductos()
    {
        using var con = new NpgsqlConnection(Conexion);
        con.Open();
        string sql = "SELECT id_producto, codigo, nombre, categoria, precio, stock " +
                     "FROM productos ORDER BY id_producto";
        using var cmd = new NpgsqlCommand(sql, con);
        using var r = cmd.ExecuteReader();

        Console.WriteLine($"\n{"ID",-4}{"Codigo",-8}{"Nombre",-28}{"Categoria",-12}{"Precio",10}{"Stock",8}");
        while (r.Read())
        {
            Console.WriteLine($"{r.GetInt32(0),-4}{r.GetString(1),-8}{r.GetString(2),-28}" +
                              $"{r.GetString(3),-12}{r.GetDecimal(4),10:N2}{r.GetInt32(5),8}");
        }
    }

    // ---------- 2. Buscar con un parametro ----------
    static void BuscarProductos()
    {
        string texto = LeerTexto("Escribe parte del nombre o la categoria: ");

        using var con = new NpgsqlConnection(Conexion);
        con.Open();
        string sql = "SELECT codigo, nombre, categoria, precio FROM productos " +
                     "WHERE nombre ILIKE @texto OR categoria ILIKE @texto ORDER BY nombre";
        using var cmd = new NpgsqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");
        using var r = cmd.ExecuteReader();

        int encontrados = 0;
        while (r.Read())
        {
            Console.WriteLine($"{r.GetString(0),-8}{r.GetString(1),-28}{r.GetString(2),-12}{r.GetDecimal(3),10:N2}");
            encontrados++;
        }
        if (encontrados == 0) Console.WriteLine("No se encontraron productos.");
    }

    // ---------- 3. Consulta con JOIN ----------
    static void VerMovimientos()
    {
        using var con = new NpgsqlConnection(Conexion);
        con.Open();
        string sql = "SELECT m.fecha, p.nombre, a.nombre, m.tipo, m.cantidad " +
                     "FROM movimientos m " +
                     "INNER JOIN productos p ON m.id_producto = p.id_producto " +
                     "INNER JOIN almacenes a ON m.id_almacen = a.id_almacen " +
                     "ORDER BY m.fecha";
        using var cmd = new NpgsqlCommand(sql, con);
        using var r = cmd.ExecuteReader();

        Console.WriteLine($"\n{"Fecha",-12}{"Producto",-28}{"Almacen",-18}{"Tipo",-9}{"Cant.",6}");
        while (r.Read())
        {
            Console.WriteLine($"{r.GetDateTime(0):yyyy-MM-dd}  {r.GetString(1),-28}{r.GetString(2),-18}" +
                              $"{r.GetString(3),-9}{r.GetInt32(4),6}");
        }
    }

    // ---------- 4. Estadistica con GROUP BY ----------
    static void Estadisticas()
    {
        using var con = new NpgsqlConnection(Conexion);
        con.Open();
        string sql = "SELECT categoria, COUNT(*), SUM(stock), AVG(precio) " +
                     "FROM productos GROUP BY categoria ORDER BY categoria";
        using var cmd = new NpgsqlCommand(sql, con);
        using var r = cmd.ExecuteReader();

        Console.WriteLine($"\n{"Categoria",-12}{"Productos",10}{"Stock total",13}{"Precio prom.",14}");
        while (r.Read())
        {
            Console.WriteLine($"{r.GetString(0),-12}{r.GetInt64(1),10}{r.GetInt64(2),13}{r.GetDecimal(3),14:N2}");
        }
    }

    // ---------- 5. Agregar registro (INSERT) ----------
    static void AgregarProducto()
    {
        string codigo    = LeerTexto("Codigo (ej. P010): ");
        string nombre    = LeerTexto("Nombre: ");
        string categoria = LeerTexto("Categoria: ");
        decimal precio   = LeerDecimal("Precio: ", 0.01m);
        int stock        = LeerEntero("Stock inicial: ", 0);

        MostrarProveedores();
        int idProveedor  = LeerEntero("ID del proveedor: ", 1);

        using var con = new NpgsqlConnection(Conexion);
        con.Open();
        string sql = "INSERT INTO productos (codigo, nombre, categoria, precio, stock, id_proveedor) " +
                     "VALUES (@codigo, @nombre, @categoria, @precio, @stock, @proveedor)";
        using var cmd = new NpgsqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@codigo", codigo);
        cmd.Parameters.AddWithValue("@nombre", nombre);
        cmd.Parameters.AddWithValue("@categoria", categoria);
        cmd.Parameters.AddWithValue("@precio", precio);
        cmd.Parameters.AddWithValue("@stock", stock);
        cmd.Parameters.AddWithValue("@proveedor", idProveedor);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Producto agregado correctamente.");
    }

    // ---------- 6. Actualizar registro (UPDATE) ----------
    static void ActualizarProducto()
    {
        int id         = LeerEntero("ID del producto a actualizar: ", 1);
        decimal precio = LeerDecimal("Nuevo precio: ", 0.01m);
        int stock      = LeerEntero("Nuevo stock: ", 0);

        using var con = new NpgsqlConnection(Conexion);
        con.Open();
        string sql = "UPDATE productos SET precio = @precio, stock = @stock WHERE id_producto = @id";
        using var cmd = new NpgsqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@precio", precio);
        cmd.Parameters.AddWithValue("@stock", stock);
        cmd.Parameters.AddWithValue("@id", id);

        int filas = cmd.ExecuteNonQuery();
        Console.WriteLine(filas > 0 ? "Producto actualizado." : "No existe un producto con ese ID.");
    }

    // ---------- 7. Eliminar registro con confirmacion (DELETE) ----------
    static void EliminarProducto()
    {
        int id = LeerEntero("ID del producto a eliminar: ", 1);

        using var con = new NpgsqlConnection(Conexion);
        con.Open();

        // Primero buscamos el producto para mostrarlo
        using (var buscar = new NpgsqlCommand("SELECT nombre FROM productos WHERE id_producto = @id", con))
        {
            buscar.Parameters.AddWithValue("@id", id);
            object? nombre = buscar.ExecuteScalar();
            if (nombre == null)
            {
                Console.WriteLine("No existe un producto con ese ID.");
                return;
            }
            Console.Write($"Seguro que deseas eliminar '{nombre}'? (S/N): ");
        }

        string respuesta = Console.ReadLine()?.Trim().ToUpper() ?? "";
        if (respuesta != "S")
        {
            Console.WriteLine("Operacion cancelada.");
            return;
        }

        using var cmd = new NpgsqlCommand("DELETE FROM productos WHERE id_producto = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Producto eliminado.");
    }

    // ================= Metodos de apoyo =================

    static void MostrarProveedores()
    {
        using var con = new NpgsqlConnection(Conexion);
        con.Open();
        using var cmd = new NpgsqlCommand("SELECT id_proveedor, nombre FROM proveedores ORDER BY id_proveedor", con);
        using var r = cmd.ExecuteReader();
        Console.WriteLine("Proveedores disponibles:");
        while (r.Read())
            Console.WriteLine($"  {r.GetInt32(0)}. {r.GetString(1)}");
    }

    // Pide un texto y no acepta campos vacios
    static string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = Console.ReadLine()?.Trim() ?? "";
            if (texto != "") return texto;
            Console.WriteLine("El campo no puede estar vacio.");
        }
    }

    // Pide un numero entero valido y mayor o igual al minimo
    static int LeerEntero(string mensaje, int minimo)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int numero) && numero >= minimo)
                return numero;
            Console.WriteLine($"Numero invalido. Debe ser un entero mayor o igual a {minimo}.");
        }
    }

    // Pide un numero decimal valido (acepta punto o coma)
    static decimal LeerDecimal(string mensaje, decimal minimo)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = (Console.ReadLine() ?? "").Replace(',', '.');
            if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal numero)
                && numero >= minimo)
                return numero;
            Console.WriteLine($"Numero invalido. Debe ser mayor o igual a {minimo}.");
        }
    }

    // Convierte los codigos de error de PostgreSQL en mensajes claros
    static string TraducirError(PostgresException ex)
    {
        return ex.SqlState switch
        {
            "23505" => "ya existe un registro con ese valor unico (ej. codigo repetido).",
            "23503" => "el registro relacionado no existe (ej. ID de proveedor invalido).",
            "23514" => "un valor no cumple la regla CHECK (ej. precio o stock negativo).",
            "23502" => "falta un campo obligatorio.",
            "3D000" => "la base de datos no existe. Ejecuta primero el script SQL.",
            "28P01" => "usuario o contrasena incorrectos.",
            _       => ex.MessageText
        };
    }
}
