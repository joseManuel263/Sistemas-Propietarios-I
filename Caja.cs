namespace MiPrimerProyecto;

public interface ICaja<T>
{
    void Guardar(T item);
    T Sacar();
}

public class Caja<T> : ICaja<T>
{
    private T contenido;

    public void Guardar(T item)
    {
        contenido = item;
    }

    public T Sacar()
    {
        return contenido;
    }

}
