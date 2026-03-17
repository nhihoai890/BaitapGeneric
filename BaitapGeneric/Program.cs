class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai5
        List<string> list = new List<string>()
        { "An", "Binh", "Chi","Dung" };
        Console.WriteLine("Nhap ten can xoa: ");
        string name = Console.ReadLine();
        if (list.Remove(name)) {
            Console.WriteLine("Da xoa thanh cong");
        }
        else
        {
            Console.WriteLine("Khong tim thay ten can xoa");
        }
        Console.ReadLine();
    }
  
}