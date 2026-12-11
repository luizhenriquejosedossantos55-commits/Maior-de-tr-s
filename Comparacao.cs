using System;

namespace comparacao_Models;

public class Comparation
{
    public int Num1 { get; set; }

    public int Num2 { get; set; }

    public int Num3 { get; set; }

    public void Verificar()
    {
        if(Num1 >= Num2 && Num1 >= Num3)
        {
            Console.WriteLine(Num1);
            
        }

        if(Num2 >= Num1 && Num2 >= Num3)
        {
            Console.WriteLine(Num2);
            
        }

        if(Num3 >= Num2 && Num3 >= Num1)
        {
            Console.WriteLine(Num3);
            
        }
    }

        public void Teste()
    {
        if(Num1 == Num2 && Num1 == Num3)
        {
            Console.WriteLine("Os números são todos iguais");
        }

        else if(Num1 != Num2 && Num2 != Num3)
        {
            Console.WriteLine(" Três valores distintos");
        }

          else if(Num1 == Num2 || Num2 == Num3 || Num1 == Num3)
        {
            Console.WriteLine(" Dois valores empatados");
        }
    }
}

