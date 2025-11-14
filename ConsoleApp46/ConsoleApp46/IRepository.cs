namespace ConsoleApp46;

public interface IRepository<T>
{
    public void Add(T alo);
    public void Removee(T alo);
    public List<T> GetAll();
}
