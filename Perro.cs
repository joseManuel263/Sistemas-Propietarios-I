namespace MiPrimerProyecto;

public class Perro: Animal
{
    public Perro(string nombre) : base(nombre)
    {
    }

    public void Ladrar()
    {
        Console.WriteLine($"{Nombre} dice: ¡Guau Guau!");
    }
}
