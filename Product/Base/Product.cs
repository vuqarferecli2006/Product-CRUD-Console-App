namespace ChatgptTask5.Base;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Count {get; set; }
    private static int count = 0;

    public Product()
    {
        count++;
        Id = count;
    }
}
