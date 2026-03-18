
using BaitapGeneric;

class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai12
        List<Student> students = new List<Student>()
{
    new Student { Id = 1, Name = "An" },
    new Student { Id = 2, Name = "Binh" },
    new Student { Id = 3, Name = "Cuong" }
};
       Console.WriteLine("Nhap ten sinh vien can tim: ");
        string name = Console.ReadLine();
        foreach(var s in students)
        {
            if(s.Name == name)
            {
                Console.WriteLine($"Sinh vien co ten {name} co Id la: {s.Id}");
            }
        }
        Console.ReadKey();

    }

  
}