class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai7
       List<int> listInt = new List<int>() { 5, 4 ,3, 2, 1};
       listInt.Sort();
        foreach (var item in listInt) { 
            Console.WriteLine(item  + "");
        }
        Console.ReadLine();
    }
  
}