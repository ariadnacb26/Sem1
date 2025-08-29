// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// determine si el número es par o impar
int num;
Console.Write("Dime un número: ");
num = int.Parse(Console.ReadLine());
if (num % 2 == 0)
{
    Console.WriteLine("El número es par.");
}
else
{
    Console.WriteLine("El número es impar");
}