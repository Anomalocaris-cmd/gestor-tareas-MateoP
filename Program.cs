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
void AgregarTarea()
{
    void AgregarTarea()
{
    Console.Write("Nombre: ");
    string nombre = Console.ReadLine() ?? "";
    Console.Write("Prioridad (1-3): ");
    int prioridad = int.Parse(Console.ReadLine() ?? "1");
    tareas.Add(new Tarea { Nombre = nombre, Prioridad = prioridad });
    Console.WriteLine("Tarea agregada.");
} 
} 
class Tarea
{
    public string Nombre { get; set; } = "";
    public int Prioridad { get; set; }
    public bool Hecha { get; set; }
}
