namespace Refact
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var product1 = new Product { Id = 1, Name = "Laptop", Price = 1200m };
            var product2 = new Product { Id = 1, Name = "Laptop", Price = 1200m };

            var order1 = new Order { Id = 101, Product = product1, Quantity = 2 };
            var order2 = new Order { Id = 101, Product = product2, Quantity = 2 };

            Console.WriteLine("Clases");
            Console.WriteLine($"Productos iguales? {product1 == product2}"); 
            Console.WriteLine($"Órdenes iguales? {order1 == order2}");       

           //Records
            var productR1 = new ProductR(1, "Laptop", 1200m);
            var productR2 = new ProductR(1, "Laptop", 1200m);

            var orderR1 = new OrderR(101, productR1, 2);
            var orderR2 = new OrderR(101, productR2, 2);

            Console.WriteLine("\nRecords");
            Console.WriteLine($"Productos iguales? {productR1 == productR2}"); 
            Console.WriteLine($"Órdenes iguales? {orderR1 == orderR2}");       

        }
    }
}
