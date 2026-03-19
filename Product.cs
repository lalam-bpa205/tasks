using System;
using System.Collections.Generic;
using System.Text;

namespace task_2
{
    internal class Product
    {
        public string name = "";
        public int price = 0;
        public int stock = 0;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                {
                    price = value;
                }
                else
                {
                    Console.WriteLine("Price can't be negative");
                }
            }
        }
        public int Stock
        {
            get { return stock; }
            set
            {
                if (value > 0)
                {
                    stock = value;
                }
                else
                {
                    Console.WriteLine("Stock can't be negative");
                }
            }

        }
        public  Product(string name,int price,int stock)
        {
            Name = name;
            Price = price;
            Stock = stock;
            Console.WriteLine("Product CTOR");
        }
    }
}
