

using BaitapGeneric;

class Program
{
    static void Main(string[] args)
    {   //Phan Mai Hoài Nhi
        //22115141122112
        //Bai18
        List<Student> students = new List<Student>()
{
    new Student { Name = "An", Score = 7.5 },
    new Student { Name = "Binh", Score = 9.0 },
    new Student { Name = "Chi", Score = 8.0 }
};
        double max = students[0].Score;

        foreach (Student s in students)
        {
            if (s.Score > max)
            {
                max = s.Score;
            }
        }

        foreach (Student s in students)
        {
            if (s.Score == max)
            {
                Console.WriteLine($"{s.Name} - {s.Score}");
            }
        }
        Console.ReadKey();

    }
  
}