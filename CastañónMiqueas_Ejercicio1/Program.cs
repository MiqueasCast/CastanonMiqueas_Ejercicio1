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

Console.Write("Ingrese su edad:");
int age = int.Parse(Console.ReadLine());
Console.Write("Ingrese su temperatura (30 - 45): ");
double temperature = double.Parse(Console.ReadLine());
Console.Write("Ingrese su saturación de oxígeno (0 - 100):");
double oxygenSaturation = double.Parse(Console.ReadLine());
Console.Write("Ingrese nivel de dolor (0-10): ");
int painLevel = int.Parse(Console.ReadLine());
Console.Write("Ingrese presión sistólica (50 - 250): ");
int systolicPressure = int.Parse(Console.ReadLine());

if (age < 0 || age > 120)
{
    Console.WriteLine("Edad no válida.");
}
else if (temperature < 30 || temperature > 45)
{
    Console.WriteLine("Temperatura no válida.");
}
else if (oxygenSaturation < 0 || oxygenSaturation > 100)
{
    Console.WriteLine("Saturación de oxígeno no válida.");
}
else if (painLevel < 1 || painLevel > 10)
{
    Console.WriteLine("Nivel de dolor no válido. Por favor, ingrese un valor entre 0 y 10.");
}
else if (systolicPressure < 50 || systolicPressure > 250)
{
    Console.WriteLine("Presión sistólica no válida.");
}
else
{
    switch (options)
    {
        case 1:
            if (oxygenSaturation < 90 || systolicPressure < 90 || systolicPressure > 140)
            {
                Console.WriteLine("Prioridad alta");
                Console.WriteLine("Acción sugerida: Ranimación inmediata");
            }
            else
            {
                if (temperature >= 38.5 || temperature < 35)
                {
                    Console.WriteLine("Prioridad alta");
                    Console.WriteLine("Acción sugerida: Evaluación médica urgente");
                }
                else if (painLevel >= 5)
                {
                    Console.WriteLine("Prioridad media");
                    Console.WriteLine("Acción sugerida: Evaluación médica en breve");
                }
                else             
                {
                    Console.WriteLine("Prioridad baja");
                    Console.WriteLine("Acción sugerida: Evaluación médica programada");
                }
            }
            break;

        case 2:

    }
}

;