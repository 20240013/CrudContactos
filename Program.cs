using Microsoft.Data.Sqlite;

class Program
{
    const string Conexion = "Data Source=contactos.db";

    static void Main()
    {
        CrearTabla();
        while (true)
        {
            Console.WriteLine("\n--- CRUD CONTACTOS ---");
            Console.WriteLine("1. Agregar contacto");
            Console.WriteLine("2. Listar contactos");
            Console.WriteLine("3. Editar contacto");
            Console.WriteLine("4. Eliminar contacto");
            Console.WriteLine("5. Salir");
            Console.Write("Opcion: ");
            switch (Console.ReadLine())
            {
                case "1": Agregar(); break;
                case "2": Listar(); break;
                case "3": Editar(); break;
                case "4": Eliminar(); break;
                case "5": return;
                default: Console.WriteLine("Opcion invalida."); break;
            }
        }
    }

    static void CrearTabla()
    {
        using var con = new SqliteConnection(Conexion);
        con.Open();
        var cmd = con.CreateCommand();
        cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Contactos (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Nombre TEXT NOT NULL,
            Telefono TEXT NOT NULL)";
        cmd.ExecuteNonQuery();
    }

    static void Agregar()
    {
        Console.Write("Nombre: ");
        var nombre = Console.ReadLine() ?? "";
        Console.Write("Telefono: ");
        var telefono = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(telefono))
        {
            Console.WriteLine("Nombre y telefono son obligatorios.");
            return;
        }

        using var con = new SqliteConnection(Conexion);
        con.Open();
        var cmd = con.CreateCommand();
        cmd.CommandText = "INSERT INTO Contactos (Nombre, Telefono) VALUES ($n, $t)";
        cmd.Parameters.AddWithValue("$n", nombre);
        cmd.Parameters.AddWithValue("$t", telefono);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Contacto agregado.");
    }

    static void Listar()
    {
        using var con = new SqliteConnection(Conexion);
        con.Open();
        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Id, Nombre, Telefono FROM Contactos";
        using var r = cmd.ExecuteReader();
        Console.WriteLine("\nID | Nombre | Telefono");
        while (r.Read())
            Console.WriteLine($"{r.GetInt32(0)} | {r.GetString(1)} | {r.GetString(2)}");
    }

    static void Editar()
    {
        Console.Write("ID del contacto a editar: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID invalido.");
            return;
        }
        Console.Write("Nuevo nombre: ");
        var nombre = Console.ReadLine() ?? "";
        Console.Write("Nuevo telefono: ");
        var telefono = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(telefono))
        {
            Console.WriteLine("Nombre y telefono son obligatorios.");
            return;
        }

        using var con = new SqliteConnection(Conexion);
        con.Open();
        var cmd = con.CreateCommand();
        cmd.CommandText = "UPDATE Contactos SET Nombre = $n, Telefono = $t WHERE Id = $id";
        cmd.Parameters.AddWithValue("$n", nombre);
        cmd.Parameters.AddWithValue("$t", telefono);
        cmd.Parameters.AddWithValue("$id", id);
        var filas = cmd.ExecuteNonQuery();
        Console.WriteLine(filas > 0 ? "Contacto actualizado." : "No existe ese ID.");
    }

    static void Eliminar()
    {
        Console.Write("ID del contacto a eliminar: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID invalido.");
            return;
        }

        using var con = new SqliteConnection(Conexion);
        con.Open();
        var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM Contactos WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        var filas = cmd.ExecuteNonQuery();
        Console.WriteLine(filas > 0 ? "Contacto eliminado." : "No existe ese ID.");
    }
}
