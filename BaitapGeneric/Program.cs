

class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai16
        Console.WriteLine("Nhap chuoi: ");
        string input = Console.ReadLine();
        Dictionary<char, int> count = new Dictionary<char, int>();
        foreach (char c in input)
        {
            if (count.ContainsKey(c))
            {
                count[c]++;
            }
            else
            {
                count[c] = 1;
            }
        }

        foreach (var item in count)
        {
            Console.WriteLine($"{item.Key} : {item.Value}");
        }
        Console.ReadKey();


    }
  
}