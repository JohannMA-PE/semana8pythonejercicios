using System;

class Program
{
    static void Main()
    {
        int n;
        double suma = 0;

        Console.Write("Ingrese la cantidad de notas que desea registrar: ");
        n = int.Parse(Console.ReadLine());

        double[] calificaciones = new double[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Ingrese la nota del estudiante {i + 1}: ");
            calificaciones[i] = double.Parse(Console.ReadLine());

            suma += calificaciones[i];
        }

        Console.WriteLine("----------------------------------------");
        Console.WriteLine("Lista de notas ingresadas:");

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Nota {i + 1}: {calificaciones[i]}");
        }

        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"Suma: {suma}");
        Console.WriteLine($"El promedio es: {suma / n}");
    }
}
