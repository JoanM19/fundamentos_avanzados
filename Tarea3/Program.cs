namespace Tarea3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var personas = new List<string> { "Ana", "Luis", "Carlos" };
            var json = JsonSerializer.Serialize(personas);

            Console.WriteLine("Personas en formato JSON:");
            Console.WriteLine(json);

            
            var resultado = personas.Where(p => p.StartsWith("C"));
            Console.WriteLine("\nNombres que comienzan con C:");
            foreach (var p in resultado)
                Console.WriteLine(p);
        }
    }
}
