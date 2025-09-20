namespace Homework4;

class Program
{
    static void Main(string[] args)
    {
        //Call Q1 method 
        static int FindLargest(int num1, int num2)
        {
            if (num1 > num2)
            {
                return num1;
            }
            else
            {
                return num2;
            }
        }

        //Call Q2 method
        static void PrintTriangle(int N, string shape)
        {
            Console.WriteLine($"N is: {N}; Shape is {shape}");

            if (shape.ToLower() == "left")
            {
                for (int i = 1; i <= N; i++)
                {
                    for (int j = 1; j <= i; j++)
                    {
                        Console.Write("*");
                    }
                    Console.WriteLine();
                }
            }

            else if (shape.ToLower() == "right")
            {
                for (int i = 1; i <= N; i++)
                {
                    for (int j = 1; j <= N - i; j++)
                    {
                        Console.Write(" ");
                    }
                    for (int k = 1; k <= i; k++)
                    {
                        Console.Write("*");
                    }
                    Console.WriteLine();

                }
            }
            else
            {
                Console.WriteLine("Invalid shape. Use 'left' or 'right'.");
            }

        }

        //Q1 method
        int a = 3, b = 5;
        int largest = FindLargest(a, b);

        Console.WriteLine("a = {0}; b = {1}", a, b);
        Console.WriteLine("The largest number is: " + largest);


        //Q2 method
        PrintTriangle(5, "left");
        Console.WriteLine();
        PrintTriangle(5, "right");
    }
}
    

