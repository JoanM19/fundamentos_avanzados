using System.Text.RegularExpressions;
using System.Xml.Linq;
using TopLevel;

Console.WriteLine("Escriba su nombre");
string? inputName = Console.ReadLine() ?? string.Empty;
Persona.Name = inputName!;


Console.WriteLine("\nEscriba su edad");
if (!int.TryParse(Console.ReadLine(), out int inputEdad))
{
    Console.WriteLine("Error: La edad debe ser un número válido.");
    return;
}
Persona.Age = inputEdad;

Console.WriteLine("\nEscriba su email");
string? inputEmail = Console.ReadLine() ?? string.Empty;
Persona.Email = inputEmail!;


bool esValido = true;

if (string.IsNullOrWhiteSpace(Persona.Name))
{
    Console.WriteLine("Error: El parámetro --name es obligatorio.");
    esValido = false;
}

if (string.IsNullOrWhiteSpace(Persona.Email) ||
    !Regex.IsMatch(Persona.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
{
    Console.WriteLine("Error: El parámetro --email no es válido.");
    esValido = false;
}

if (Persona.Age < 18)
{
    Console.WriteLine("Error: El parámetro --age debe ser un número mayor o igual a 18.");
    esValido = false;
}

if (esValido)
{
    Console.WriteLine($"Su nombre es: {Persona.Name}\n");

    Console.WriteLine($"Su edad es: {Persona.Age}\n");

    Console.WriteLine($"Su email es: {Persona.Email}");

}
