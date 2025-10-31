namespace ChatgptTask5.Interface;

public interface IProduct<T>
{
    public void Create();
    public void BuyProduct();
    public void GetProducts();
    public void AddProducts();
}
