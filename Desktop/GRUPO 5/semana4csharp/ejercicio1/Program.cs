using System;
class Program
{
    
    static void Main(string[]args)
    {
        Console.WriteLine(" ingrese la cantidad: ");
        int cant=int.Parse(Console.ReadLine());

        if(cant<0)
        {
            Console.WriteLine("agotado");
        }
        if(cant>=1 && cant<10)
        {
            Console.WriteLine("stock bajo");
        }
        if(cant>=11 && cant<50)
        {
            Console.WriteLine("stock medio");

        }
        if(cant>50)
        {
            Console.WriteLine("Stock alto");
        }


    }
}