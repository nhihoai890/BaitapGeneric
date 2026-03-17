class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai6
        List<string> list = new List<string>()
        { "An", "Binh", "Chi","Dung" };
        string name = Console.ReadLine();
        if (list.Contains(name)) {
            Console.WriteLine("Co ten trong list");
        }
        else
        {
            Console.WriteLine("Khong co ten trong list");
        }
        Console.ReadLine();
    }
  
}