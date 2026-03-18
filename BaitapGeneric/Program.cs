
using BaitapGeneric;

class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai11
        List<Student> students = new List<Student>()
{
    new Student { Id = 1, Name = "An" },
    new Student { Id = 2, Name = "Binh" },
    new Student { Id = 3, Name = "Cuong" }
};
        foreach (Student s in students)
        {
            Console.WriteLine($"Id: {s.Id}, Name: {s.Name}");
        }
        Console.ReadLine();

    }

  
}