int options = 0;
bool valid = false;

while (!valid)
{
    Console.WriteLine("Menú");
    Console.WriteLine("1. Emergencia");
    Console.WriteLine("2. Consulta");
    Console.WriteLine("3. Pediatría");
    Console.WriteLine("4. Trumatología");

    string inputUser = Console.ReadLine();

    if (int.TryParse(inputUser, out options))
    {
        valid = true;
    }
    else
    {
        Console.WriteLine("Entrada no válida. Por favor, ingrese un número.");
    }
}

