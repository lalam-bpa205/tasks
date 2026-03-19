namespace task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Admin admin = new Admin();
            Customer customer = new Customer();
            Phone phone = new Phone("Iphone",3500,50,"16Promax",250);
            Laptop laptop = new Laptop("Asus", 2500, 10, 32, "i5- 10300H");
            Order order = new Order("order", 2000, 20, "lala", "macbook", 2);
            Product product = new Product("samsung", 500, 200);

            Console.WriteLine(order.Stock);
            Console.WriteLine(order.Quantity);
            Console.WriteLine(order.Product);
            Console.WriteLine(order.Customer);
            Console.WriteLine(order.TotalPrice);


        }
    }
}
