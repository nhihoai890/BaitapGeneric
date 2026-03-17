class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai4
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        int count = 0;
        foreach (int num in numbers)
        {
            if (num % 2 == 0)
            {
                count++;
            }
        }

        Console.WriteLine("So luong so chan: " + count);
        Console.ReadLine();
    }
  
}