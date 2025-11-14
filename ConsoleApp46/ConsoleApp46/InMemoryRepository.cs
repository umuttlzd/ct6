
namespace ConsoleApp46;

public class InMemoryRepository<T>:IRepository<T>
{
    public List<T> items=new List<T>();

    public void Add(T alo)
    {
        Console.WriteLine($"Telebe elave olundu: {alo}");
        items.Add(alo);
    }

    public void Removee(T alo)
    {
        Console.WriteLine($"Telebe silindi: {alo}");
        items.Remove(alo);
    }

    public List<T> GetAll()
    {
        return items;
    }

}
