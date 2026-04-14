using System;

class Program
{
    
    static void Main(string[]args)
    {

        Console.WriteLine(" ingrese la cantidad de metros cubicos que consume en agua: ");
        double consmens=double.Parse(Console.ReadLine());


        if(consmens<=10 && consmens>0)
        {
            consmens=consmens*1.20;
        }
        else if(consmens>=11 && consmens<=30)
        {
            consmens=consmens*2.50;
        }
        else
        {
            consmens = consmens*4.00;
        }
        Console.WriteLine($" El precio a pagar es : "+ consmens);

}   }  
