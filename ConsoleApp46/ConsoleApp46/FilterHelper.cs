using ConsoleApp46;

public static class FilterHelper
{
    public static List<Product> FilterProducts(List<Product> products, ProductFilter filter)
    {
        List<Product> netice = new List<Product>();

        foreach (var p in products)
        {
            if (filter(p))
                netice.Add(p);
        }

        return netice;
    }
}