namespace ConsoleAppSTRUCT;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter number of students:");
        int n = Convert.ToInt32(Console.ReadLine());
        student[] students = new student[n];

        for (int i = 0; i < n; i++)
        {
            student s = new student();
            Console.WriteLine($"Enter details for student {i + 1}:");

            Console.Write("ID: ");
            s.id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Name: ");
            s.name = Console.ReadLine();

            Console.Write("Marks: ");
            s.marks = Convert.ToDouble(Console.ReadLine());

            students[i] = s;

            Console.WriteLine($"Details of student {s.name}: ID = {s.id}, Name = {s.name}, Marks = {s.marks}");
            Console.WriteLine("\n///////////////////////////////////////////////////////////////\n");
        }

   
        double totalMarks = 0;
        for (int i = 0; i < n; i++)
        {
            totalMarks += students[i].marks;

            if (students[i].marks >= 50)
                Console.WriteLine($"Student {students[i].name} has passed with marks {students[i].marks}");
            else
                Console.WriteLine($"Student {students[i].name} has failed with marks {students[i].marks}");
        }

      
        double averageMarks = totalMarks / n;
        Console.WriteLine("\n///////////////////////////////////////////////////////////////");
        Console.WriteLine($"Average marks of all students: {averageMarks}");
        Console.WriteLine($"Total number of students: {n}");

        
        double highestMarks = double.MinValue;
        double lowestMarks = double.MaxValue;
        student topStudent = new student();
        student lowestStudent = new student();

        for (int i = 0; i < n; i++)
        {
            if (students[i].marks > highestMarks)
            {
                highestMarks = students[i].marks;
                topStudent = students[i];
            }
            if (students[i].marks < lowestMarks)
            {
                lowestMarks = students[i].marks;
                lowestStudent = students[i];
            }
        }

        Console.WriteLine("\n///////////////////////////////////////////////////////////////");
        Console.WriteLine($"Top student: {topStudent.name}, Marks: {highestMarks}");
        Console.WriteLine($"Lowest student: {lowestStudent.name}, Marks: {lowestMarks}");
        Console.WriteLine("\n///////////////////////////////////////////////////////////////");
        Console.WriteLine($"Thank you for using the student management system.");
    }
}
