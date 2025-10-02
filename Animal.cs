namespace MiPrimerProyecto;

public class Animal
{
    public string Nombre { get; set; }

    public Animal(string nombre)
    {
        Nombre = nombre;
    }

    public void Presentarse()
    {
        Console.WriteLine($"Soy un animal llamado: {Nombre}");
    }
}