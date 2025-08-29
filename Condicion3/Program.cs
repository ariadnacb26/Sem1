// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
//Datos 
Console.WriteLine("Elige una opción: ");
Console.WriteLine("1. Nombre");
Console.WriteLine("2. Edad");
Console.WriteLine("3. Altura");

int opcion = int.Parse(Console.ReadLine());

switch (opcion)
{
    case 1:
        Console.Write("Dime tu nombre: ");
        string nombre = Console.ReadLine();
        Console.WriteLine("Hola " + nombre);
        break;
    case 2:
        Console.Write("Dime tu edad: ");
        int edad = int.Parse(Console.ReadLine());
        Console.WriteLine("Tienes " + edad + " años");
        break;
    case 3:
        Console.Write("Dime tu altura:");
        float altura = float.Parse(Console.ReadLine());
        Console.WriteLine("Mides " + altura + " metros");
        break;
}
