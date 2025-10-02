namespace MiPrimerProyecto;

public interface IVolador
{
    void Volar();
}

public class Pajaro: Animal, IVolador
{
    public Pajaro(string nombre) : base(nombre)
    {
    }

    public void Volar()
    {
        Console.WriteLine($"{Nombre} está volando.");
    }
}
