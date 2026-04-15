using System;

class Program
{
    static void Main()
    {
        
        int[,] estoque = new int[2, 2];

        estoque[0, 0] = 15; 
        estoque[0, 1] = 20; 
        estoque[1, 0] = 10;
        estoque[1, 1] = 30; 

    
        int total = estoque[1, 0] + estoque[1, 1];

        
        Console.WriteLine($"O total acumulado na Prateleira Inferior é: {total}");
    }
}
