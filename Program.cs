using System;

class Program
{
    static void ModificarNumero(int numero)
    {
        numero = 100;
        Console.WriteLine($"Valor dentro del método: {numero}");
    }

    static void ModificarArreglo(int[] numeros)
    {
        numeros[0] = 100;
        Console.WriteLine($"Primer elemento dentro del método: {numeros[0]}");
    }

    static void Main()
    {
        int numeroOriginal = 10;
        int[] arregloNumeros = { 10, 20, 30 };
        //decs

        Console.WriteLine("Valores antes de llamar a los métodos:");
        Console.WriteLine($"Número: {numeroOriginal}");
        Console.WriteLine($"Primer elemento del arreglo: {arregloNumeros[0]}");

        Console.WriteLine();

        ModificarNumero(numeroOriginal);
        ModificarArreglo(arregloNumeros);

        Console.WriteLine();

        Console.WriteLine("Valores después de llamar a los métodos:");
        Console.WriteLine($"Número: {numeroOriginal}");
        Console.WriteLine($"Primer elemento del arreglo: {arregloNumeros[0]}");
    }
}