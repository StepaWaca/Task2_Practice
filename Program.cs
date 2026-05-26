using System;

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DrawDiamond(7);
            Console.ReadKey();
        }

        public static void DrawDiamond(int diagonalLength)
        {
            if (diagonalLength<=0||diagonalLength%2==0)
            {
                Console.WriteLine("Длинна диагоналей должна быть положительными нечетным числом.");
                return; 
            }
            Console.WriteLine($"Ромб с длинной диагоналей {diagonalLength}.");
            int count = 0;
            int center = diagonalLength / 2;
            for (int i = 0; i < diagonalLength; i++)
            {
                for (int j = 0; j < diagonalLength; j++)
                {
                    if ((j == center-count) || (j == count + center))
                    {
                        Console.Write('x');
                    }
                    else
                    {
                        Console.Write(' ');
                    }
                }
                count++;
                if (count>center)
                {
                    count = -center+1;
                }
                Console.WriteLine();
            }
        }
    }
}
