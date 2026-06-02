namespace ToDo{
public class Tarea
{

    private int Duracion;
    public int TareaID { get; set; }
    public string Descripcion { get; set; }
    public int duracion { get => Duracion; 
            set
            {
                if(value < 0 && value > 10)
                {
                    Console.WriteLine("La duración debe ser entre 0 y 10 horas");
                }
                else
                {
                    Duracion = value;
                }
                
            } }

    public Tarea() //CONSTRUCTOR
        {
            Descripcion = "Tarea sin descripción";
        }
}

}