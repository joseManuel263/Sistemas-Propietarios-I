namespace MiPrimerProyecto;

public interface IRepositorio<T>
{
    void Agregar(T item);  // ← Ya sin <T>
    T Get(int index);
}

public class Repositorio<T> : IRepositorio<T>
{
    private List<T> Items = new List<T>();

    public void Agregar(T item)
    {
        Items.Add(item);
    }

    public T Get(int index)
    {
        return Items[index];
    }
}
