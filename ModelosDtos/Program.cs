namespace ModelosDtos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var cdto = new CustomerDto(1, "Ana", "ana@mail.com");
            var cal = new CustomerClass { Id = 1, Name = "Ana", Email = "ana@mail.com" };

            Console.WriteLine("Antes de modificación:");
            Console.WriteLine($"DTO: {cdto.Name}");
            Console.WriteLine($"Class: {cal.Name}");

            cal.Name = "Pedro";

            Console.WriteLine("\nDespués de intento de modificación:");
            Console.WriteLine($"DTO (son inmutable): {cdto.Name}");
            Console.WriteLine($"Class (son mutable): {cal.Name}");
        }
    }
}
