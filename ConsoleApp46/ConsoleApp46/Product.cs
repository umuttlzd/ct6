namespace ConsoleApp46;
public delegate bool ProductFilter(Product product);
public class Product
{
    public string Name { get; set; }
    public int Price { get; set; }
    public string Category { get; set; }
    public override string ToString()
    {
        return $"{Name} - ${Price} - {Category}";
    }
}
