using System;
using System.Dynamic;
using System.Reflection;
using System.Runtime.CompilerServices;


//Name Conventions:
//m_ members
//c_ current
//o_ outer
public class Customer
{
    public string m_Name {get; set;}  

    //Can't be negative, that is bank's problem, not ours
    public uint m_Money {get; private set;}
    
    public Cart m_Cart;
    public Customer(uint money, string name)
    {
        Console.WriteLine($"Welcome {name}");
        m_Name = name;
        m_Money = money;
        m_Cart.products = new List<Product>();
    }

    public void printCart()
    {
        Console.WriteLine($"{m_Name}' Cart");
        Console.WriteLine("Name:            Price:");
        foreach(Product c_Product in m_Cart.products){
            Console.WriteLine($"{c_Product.m_Name}            {c_Product.m_Price}");
        }
    }

    public bool sellCart()
    {
        Console.WriteLine("Checking your request...");

        uint cost = 0;
        foreach(Product c_Product in m_Cart.products)
        {
            cost += c_Product.m_Price;
        }

        if(cost > m_Money)
        {
            return false;
        }

        Console.WriteLine("Thank you for you purchase");
        m_Cart.products.Clear();
        m_Money -= cost;
        return true;
    }
}
public class Product
{
    public uint m_Price {get;private set;}
    public string m_Name{get;}

    public Product(uint price, string name)
    {
        m_Price = price;
        m_Name = name;
    }

    public void addToCart(Cart o_Cart)
    {
        o_Cart.products.Add(this);
    }
}

public struct Cart
{
    public List<Product> products;
}

class Program{
    static void Main(){
        Customer Jacualmal = new Customer(120u, "Jacualmal");

        var table = new List<Product>
        {
            new Product(10u, "Orange"),
            new Product(3u,  "Apple"),
            new Product(5u,  "Banana"),
            new Product(100u,"Pc"),
        };

        while (true)
        {
            int indx = 0;
            Console.WriteLine($"{Jacualmal.m_Name} what do you need?");

            Console.WriteLine("Name:  Price:");
            foreach (Product c_Product in table)
            {
                Console.WriteLine($"{indx}-{c_Product.m_Name} {c_Product.m_Price}");
                indx++;
            }
            Console.WriteLine($"{indx}-Fullfill Request");
            Console.WriteLine($"{indx + 1}-Delete product");
            Console.WriteLine($"{indx + 2}-Check Money");
            Console.WriteLine($"-1-Exit");

            if(!int.TryParse(Console.ReadLine(), out int op))
            {
                Console.WriteLine("Not a Number");
                continue;
            }
            if(op == indx)
            {
                if (!Jacualmal.sellCart())
                {
                    Console.WriteLine("Not enough Money");
                }
            }
            else if(op == indx + 1)
            {
                Jacualmal.printCart();
                Console.WriteLine("Introduce Indx to delete or -1 to cancel");

                if(!int.TryParse(Console.ReadLine(), out int op2))
                {
                    Console.WriteLine("Not a Number");
                    continue;
                }

                if(op2 != -1)
                {
                    Jacualmal.m_Cart.products.RemoveAt(op2 - 1);
                }
            }
            else if(op == indx + 2)
            {
                Console.WriteLine($"Money: {Jacualmal.m_Money}");
            }
            else if(op == -1)
            {
                break;
            }
            else if(op < indx)
            {
                Console.WriteLine($"{table[op].m_Name} added to your cart");
                table[op].addToCart(Jacualmal.m_Cart);
            }
        }
       
    }
}