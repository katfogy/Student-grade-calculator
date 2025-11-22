using System;

class Student
{
    public string Name { get; set; }
    public int[] Scores { get; set; }

    public Student(string name, int subjectCount)
    {
        Name = name;
        Scores = new int[subjectCount];
    }

    public int TotalScore()
    {
        int total = 0;
        foreach (int score in Scores)
        {
            total += score;
        }
        return total;
    }

    public double AverageScore()
    {
        return (double)TotalScore() / Scores.Length;
    }

    public char Grade()
    {
        double avg = AverageScore();

        if (avg >= 70) return 'A';
        else if (avg >= 60) return 'B';
        else if (avg >= 50) return 'C';
        else if (avg >= 45) return 'D';
        else if (avg >= 40) return 'E';
        else return 'F';
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter number of students: ");
        int studentCount = int.Parse(Console.ReadLine());

        Console.Write("Enter number of subjects: ");
        int subjectCount = int.Parse(Console.ReadLine());

        // Subject names
        string[] subjectNames = new string[subjectCount];
        Console.WriteLine("\nEnter Subject Names:");
        for (int i = 0; i < subjectCount; i++)
        {
            Console.Write($"Subject {i + 1}: ");
            subjectNames[i] = Console.ReadLine();
        }

        // Students array
        Student[] students = new Student[studentCount];

        Console.WriteLine("\n=== ENTER STUDENT DATA ===");

        for (int i = 0; i < studentCount; i++)
        {
            Console.Write($"\nEnter name of student {i + 1}: ");
            string name = Console.ReadLine();

            students[i] = new Student(name, subjectCount);

            for (int j = 0; j < subjectCount; j++)
            {
                Console.Write($"Enter score for {subjectNames[j]}: ");
                students[i].Scores[j] = int.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("\n=== STUDENT REPORT ===");

        foreach (var student in students)
        {
            Console.WriteLine("\n------------------------------------");
            Console.WriteLine($"Student: {student.Name}");

            // Display each subject score
            for (int i = 0; i < subjectCount; i++)
            {
                Console.WriteLine($"{subjectNames[i]}: {student.Scores[i]}");
            }

            Console.WriteLine($"Total Score: {student.TotalScore()}");
            Console.WriteLine($"Average Score: {student.AverageScore():F2}");
            Console.WriteLine($"Grade: {student.Grade()}");
        }

        Console.WriteLine("\nProcessing completed.");
    }
}
