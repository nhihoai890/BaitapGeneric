class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai8
       List<int> listInt = new List<int>() { 5, 4 ,3, 2, 1};
        listInt.Reverse();
        Console.WriteLine(" Danh sach sau khi dao nguoc: ");
        foreach (var item in listInt)
        {
            Console.WriteLine(item + " ");
        }
        Console.ReadLine();
    }
  
}