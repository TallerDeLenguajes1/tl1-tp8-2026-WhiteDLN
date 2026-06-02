using ToDo;

Random random = new Random();
int CantidadTareas = random.Next(1, 10);
List<Tarea> Tareas = new List<Tarea>();

Console.WriteLine($"Se van a crear {CantidadTareas} tareas.");

CrearTareas(Tareas, CantidadTareas);

MostrarTareas(Tareas);

List<Tarea> TareasRealizadas = new List<Tarea>();
int seleccion = 1;
do
{
    Console.WriteLine("Seleccione que accion desea realizar: (2:Buscar Descripcion de tarea, 1: Mover tarea a lista de tareas realizadas, 0: Finalizar)");
    if (int.TryParse(Console.ReadLine(), out seleccion))
    {
        switch (seleccion)
        {
            case 2:
                Console.WriteLine("Ingrese la descripción de la tarea a buscar:");
                string descripcionBuscada = Console.ReadLine();
                var tareasEncontradas = Tareas.Where(t => t.Descripcion.Contains(descripcionBuscada, StringComparison.OrdinalIgnoreCase)).ToList();
                if (tareasEncontradas.Any())
                {
                    Console.WriteLine("Tareas encontradas:");
                    foreach (var tarea in tareasEncontradas)
                    {
                        Console.WriteLine($"ID: {tarea.TareaID}, Descripción: {tarea.Descripcion}, Duración: {tarea.duracion} horas");
                    }
                }
                else
                {
                    Console.WriteLine("No se encontraron tareas con esa descripción.");
                }
                break;
            case 1:
                int continuar = 1;
do
{
    Console.WriteLine("¿Desea mover una tarea a lista de tareas realizadas? (1: Sí, 0: No)");
    if (int.TryParse(Console.ReadLine(), out continuar) && continuar == 1)
    {
        Console.WriteLine("Ingrese el ID de la tarea a mover:");
        if (int.TryParse(Console.ReadLine(), out int tareaIDElegida))
        {
            Tarea tareaAMover = Tareas.FirstOrDefault(t => t.TareaID == tareaIDElegida);
            if (tareaAMover != null)
            {
                TareasRealizadas.Add(tareaAMover);
                Tareas.Remove(tareaAMover);
                Console.WriteLine($"Tarea ID {tareaIDElegida} movida a tareas realizadas.");
            }
            else
            {
                Console.WriteLine("Tarea no encontrada.");
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida. Por favor, ingrese un número.");
        }
    }
}while(continuar == 1);
                break;
            case 0:
                Console.WriteLine("Finalizando programa.");
                break;
            default:
                Console.WriteLine("Opción no válida. Por favor, seleccione 2, 1 o 0.");
                break;
        }
    }
    else
    {
        Console.WriteLine("Entrada inválida. Por favor, ingrese un número.");
    }
}while(seleccion == 1);


MostrarTareas(Tareas);
MostrarTareasRealizadas(TareasRealizadas);

static void CrearTareas(List<Tarea> tareas, int cantidad)
{
    Random random = new Random();
    for (int i = 0; i < cantidad; i++)
    {
        Tarea tarea = new Tarea();
        tarea.TareaID = i + 1;
        tarea.Descripcion = $"Tarea {tarea.TareaID}";
        tarea.duracion = random.Next(1, 8);
        tareas.Add(tarea);
    }
}

void MostrarTareas(List<Tarea> tareas)
{
    Console.WriteLine("Tareas creadas:");
    foreach (var tarea in tareas)
    {
        Console.WriteLine($"ID: {tarea.TareaID}, Descripción: {tarea.Descripcion}, Duración: {tarea.duracion} horas");
    }
}

void MostrarTareasRealizadas(List<Tarea> tareasRealizadas)
{
    Console.WriteLine("Tareas realizadas:");
    foreach (var tarea in tareasRealizadas)
    {
        Console.WriteLine($"ID: {tarea.TareaID}, Descripción: {tarea.Descripcion}, Duración: {tarea.duracion} horas");
    }
}