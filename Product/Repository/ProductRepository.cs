using ChatgptTask5.Base;
using ChatgptTask5.Interface;
using System.Collections.Generic;

namespace ChatgptTask5.Repository;

public class ProductRepository<T> : IProduct<T>
{
    private readonly List<Product> _products = new List<Product>();

    public void Create()
    {
        Product product = new Product();
        Console.WriteLine("Mehsulun adini daxil edin:");
        string product_name = Console.ReadLine();
        while (_products.Any(p => p.Name == product_name))
        {
            Console.WriteLine("Bu mehsul movcuddur");
            Console.WriteLine("Basqa mehsul elave edin");
            product_name = Console.ReadLine();
        }
        product.Name = product_name;
        Console.WriteLine("Mehsulun qiymetini daxil edin");
        decimal.TryParse(Console.ReadLine(), out decimal price);
        product.Price = price;
        Console.WriteLine("Mehsulun sayini daxil edin");
        int.TryParse(Console.ReadLine(), out int count);
        product.Count = count;
        _products.Add(product);
    }

    public void GetProducts()
    {
        Console.WriteLine("Mehsul Siyahisi:");
        foreach (Product item in _products)
        {

            Console.WriteLine($"Mehsulun Id:{item.Id}  Mehsulun Adi:{item.Name}  Mehsulun Qiymeti:{item.Price}  Mehsulun Sayi:{item.Count}");
        }
    }

    public void BuyProduct()
    {
        Console.WriteLine("Almaq istediyiniz mehsulun adini daxil edin:");
        string name = Console.ReadLine();

        //Console.WriteLine("Almaq istediyiz mehsulun Id-ni daxil edin:");
        //int.TryParse(Console.ReadLine(), out int id);
        var product = _products.FirstOrDefault(p => p.Name == name);
        if (product == null)
        {
            Console.WriteLine("Bu adda mehsul yoxdur!!!");
            return;
        }
        else
        {
            Console.WriteLine("Almaq istediyiniz mehsulun miqdarini daxil edin");
            int.TryParse(Console.ReadLine(), out int count);
            if (count <= 0)
            {
                Console.WriteLine("The count should be greater than 0");
                return;
            }
            if (product.Count >= count)
            {
                decimal value = count * product.Price;
                
                product.Count -= count;
                Console.WriteLine($"Odeyeceyiniz mebleg:{value}");
                Console.WriteLine("Zehmet olmasa odenisi daxil edin:");
                decimal.TryParse(Console.ReadLine(),out decimal amount);
                decimal remainder = amount - value ;
                if (amount <= 0)
                {
                    Console.WriteLine("The amount should be greater than 0 ");
                    return;
                }
                if(amount==value)
                {
                    Console.WriteLine("Mebleg odenildi,Tesekkurler:)");
                    if(product.Count == 0)
                    {
                        _products.Remove(product);
                    }
                    return ;
                }
                else if (amount>value)
                {
                    Console.WriteLine($"Odenis edildi,artiq qalan mebleg:{remainder}.Tesekkurler:)");
                    if (product.Count == 0)
                    {
                        _products.Remove(product);
                    }
                    return ;
                }
            }
            else
            {
                Console.WriteLine("Please enter correct format!!!");
                return ;
            }
        }
    }

    public void AddProducts()
    {
        Console.WriteLine("Elave etmek istediyin mehsulun adini qeyd et:");
        string name=Console.ReadLine();
        var product=_products.FirstOrDefault(p => p.Name == name);
        if (product == null)
        {
            Console.WriteLine("Mehsul tapilmadi");
        }
        else
        {
            Console.WriteLine("Elave etmek istediyiniz mehsulun miqdarini yazin:");
            int.TryParse(Console.ReadLine(), out int count);
            if (count <= 0)
            {
                Console.WriteLine("The count should be greater than 0");
                return ;
            }
            else
            {
                product.Count += count;
                Console.WriteLine("Add procces successfulled");
            }
        }
    }
}
