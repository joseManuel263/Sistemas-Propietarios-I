namespace MiPrimerProyecto;

public interface IAlmacen
{
    void Guardar(string item);
    void Obtener();
}

public class Almacen: IAlmacen
{
    private string Item;

    public void Guardar(string item)
    {
        Item = item;
    }

    public void Obtener()
    {
        Console.WriteLine($"item guardado: {Item}");
    }

}
