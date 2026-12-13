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
            Console.WriteLine("Pendiente: agregar");
            break;
        case "2":
            Console.WriteLine("Pendiente: listar");
            break;
        case "3":
            Console.WriteLine("Pendiente: marcar");
            break;
        case "4":
            Console.WriteLine("Pendiente: eliminar");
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

class Tarea
{
    public string Nombre { get; set; } = "";
    public int Prioridad { get; set; }
    public bool Hecha { get; set; }
}
