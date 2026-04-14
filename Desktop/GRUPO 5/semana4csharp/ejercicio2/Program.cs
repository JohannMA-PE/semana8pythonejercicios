using System;

class Program
{
    
    static void Main(string[]args)
    {

        Console.WriteLine("ingrese la velocidad");
int Vel=int.Parse(Console.ReadLine());

if(Vel<=80)
{
    Console.WriteLine("velocidad permitida");

}
else
{
    Console.WriteLine("exceso de velocidad");
}

    }
}