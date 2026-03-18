

class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai15
        Dictionary<string, string> dict = new Dictionary<string, string>();

        dict.Add("hello", "xin chao");
        dict.Add("cat", "con meo");
        dict.Add("dog", "con cho");

        Console.Write("Nhap tu tieng Anh: ");
        string word = Console.ReadLine();

        if (dict.ContainsKey(word))
        {
            Console.WriteLine("Nghia: " + dict[word]);
        }
        else
        {
            Console.WriteLine("Khong tim thay");
        }
        Console.ReadLine();

    }
  
}