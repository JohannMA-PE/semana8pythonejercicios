using System;
using System.Runtime.InteropServices;

class Program
{
    
    static void Main(string[]args)
    {

        Console.WriteLine(" ingrese tipo de cliente: ");
        int tipocli=int.Parse(Console.ReadLine());
        Console.WriteLine(" ingrese precio: ");
        double precio=double.Parse(Console.ReadLine());

        if(tipocli==1)
        {
            precio = precio;
        }
        else if(tipocli==2)
        {
            precio = precio*0.9;
        }
        else
        {
            precio = precio*0.75;
        }
        Console.WriteLine($" El precio final es: "+ precio);

}   }  
