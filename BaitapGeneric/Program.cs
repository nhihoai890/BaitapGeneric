
class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai10
        List <int> numbers = new List<int>() { 1,2,3,4,5};
        int min = numbers[0];
        foreach(int n in numbers)
        {
            if(n < min)
            {
                min = n;
            }
        }
        Console.WriteLine("So nho nhat: " + min);
        Console.ReadLine();

    }
  
}