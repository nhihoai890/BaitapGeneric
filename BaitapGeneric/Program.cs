class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai9
       List<int> listInt = new List<int>() {1,1,2,2,3,3,4,4,5,5};
       List<int> newList = listInt.Distinct().ToList();
       
        foreach (var item in newList)
        {
            Console.WriteLine(item + "");
        }
        Console.ReadLine();
    }
  
}