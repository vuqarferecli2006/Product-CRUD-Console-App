using ChatgptTask5.Base;
using ChatgptTask5.Interface;
using ChatgptTask5.Repository;

namespace ChatgptTask5.Menu;

public class MenuRepository : IMenu
{
    ProductRepository<Product> _productRepository=new ProductRepository<Product>();
    public void ManiMenu()
    {
        Console.WriteLine("1-Open Menu");
        Console.WriteLine("2-Close Menu");
        int.TryParse(Console.ReadLine(), out int request);
        while (request == 1)
        {
            Console.WriteLine("1-Create Product");
            Console.WriteLine("2-Show Product");
            Console.WriteLine("3-Buy Product");
            Console.WriteLine("4-Add Product");
            int.TryParse(Console.ReadLine(), out int result);
            switch (result)
            {
                case 1:
                    _productRepository.Create();
                    break;
                case 2:
                    _productRepository.GetProducts();
                    break;
                case 3:
                    _productRepository.BuyProduct();
                    break;
                case 4:
                    _productRepository.AddProducts();
                    break;
                default:
                    Console.WriteLine("Please enter correct format");
                    int.TryParse(Console.ReadLine(), out result);
                    break;
            }
            Console.WriteLine("1-Open Menu");
            Console.WriteLine("2-Close Menu");
            int.TryParse(Console.ReadLine(), out request);
        }
    }
}
