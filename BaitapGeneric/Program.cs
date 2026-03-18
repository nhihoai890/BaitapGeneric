
using BaitapGeneric;

class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai14
        List<Student> students = new List<Student>()
{
    new Student { Id = 1, Name = "An" },
    new Student { Id = 2, Name = "Binh" },
    new Student { Id = 3, Name = "Cuong" }
};

        Console.WriteLine("Nhap ID sinh vien can xoa: ");
        int id = int.Parse(Console.ReadLine());
        Student found = students.Find(s => s.Id == id);
        if (found != null){
            students.Remove(found);
            Console.WriteLine("Da xoa");
        }
        else
        {
            Console.WriteLine("Khong tim thay sinh vien");
        }
        Console.ReadLine();

    }
    

  
}