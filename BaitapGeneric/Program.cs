class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai3
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        int max = numbers[0];
        foreach (int number in numbers)
        {
            if (number > max)
            {
                max = number;
            }
        }
        Console.WriteLine("Max: " + max);
        Console.ReadLine();

    }
  
}