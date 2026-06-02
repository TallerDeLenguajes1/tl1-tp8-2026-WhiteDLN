namespace ToDo{
public class Tarea
{
    public int TareaID { get; set; }
    public string Descripcion { get; set; }
    public int Duracion { get; set; }

    public Tarea() //CONSTRUCTOR
        {
            Descripcion = "Tarea sin descripción";
        }
}

}