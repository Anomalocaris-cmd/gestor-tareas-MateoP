var tareas = new List<Tarea>();
string opcion = "";

while (opcion != "5")
{
    Console.WriteLine();
    Console.WriteLine("=== GESTOR DE TAREAS ===");
    Console.WriteLine("1. Agregar tarea");
    Console.WriteLine("2. Listar tareas");
    Console.WriteLine("3. Marcar como hecha");
    Console.WriteLine("4. Eliminar tarea");
    Console.WriteLine("5. Salir");
    Console.Write("Opción: ");
    opcion = Console.ReadLine() ?? "5";

    switch (opcion)
    {
        case "1":
            AgregarTarea();
            break;
        case "2":
            ListarTareas();
            break;
        case "3":
            MarcarHecha();
            break;
        case "4":
            EliminarTarea();
            break;
        case "5":
            Console.WriteLine("Adiós");
            break;
        default:
            Console.WriteLine("Opción no válida");
            break;
    }
}

// Funciones
void EliminarTarea()
{
    Console.Write("Número de tarea: ");
    if (!int.TryParse(Console.ReadLine(), out int numero) || numero < 1 || numero > tareas.Count)
    {
        Console.WriteLine("Número no válido.");
        return;
    }
    var orden = tareas.OrderBy(t => t.Prioridad).ToList();
    tareas.Remove(orden[numero - 1]);
    Console.WriteLine("Tarea eliminada.");
} 
void MarcarHecha()
{
    Console.Write("Número de tarea: ");
    if (!int.TryParse(Console.ReadLine(), out int numero) || numero < 1 || numero > tareas.Count)
    {
        Console.WriteLine("Número no válido.");
        return;
    }
    var orden = tareas.OrderBy(t => t.Prioridad).ToList();
    orden[numero - 1].Hecha = true;
    Console.WriteLine("Tarea completada.");
} 
void ListarTareas()
{
    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas.");
        return;
    }
    int numero = 1;
    foreach (var t in tareas.OrderBy(t => t.Prioridad))
    {
        string estado = t.Hecha ? "Hecha" : "Pendiente";
        Console.WriteLine($"{numero}. [{t.Prioridad}] {t.Nombre} - {estado}");
        numero++;
    }
}
void AgregarTarea()
{
    Console.Write("Nombre: ");
    string nombre = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(nombre))
    {
        Console.WriteLine("El nombre no puede estar vacío.");
        return;
    }
    Console.Write("Prioridad (1-3): ");
    if (!int.TryParse(Console.ReadLine(), out int prioridad) || prioridad < 1 || prioridad > 3)
    {
        Console.WriteLine("Prioridad no válida.");
        return;
    }
    tareas.Add(new Tarea { Nombre = nombre, Prioridad = prioridad });
    Console.WriteLine("Tarea agregada.");
}
class Tarea
{
    public string Nombre { get; set; } = "";
    public int Prioridad { get; set; }
    public bool Hecha { get; set; }
}