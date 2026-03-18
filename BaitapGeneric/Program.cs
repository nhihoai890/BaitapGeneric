

class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai17
        List<int> numbers = new List<int> { 1, 2, 2, 3, 3, 3, 4 };

        Dictionary<int, int> count = new Dictionary<int, int>();

        foreach (int n in numbers)
        {
            if (count.ContainsKey(n))
                count[n]++;
            else
                count[n] = 1;
        }

        int maxCount = 0;
        int result = 0;

        foreach (var item in count)
        {
            if (item.Value > maxCount)
            {
                maxCount = item.Value;
                result = item.Key;
            }
        }

        Console.WriteLine("So xuat hien nhieu nhat: " + result);
        Console.ReadKey();


    }
  
}