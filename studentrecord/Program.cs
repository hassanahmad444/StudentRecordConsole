List<Student> students =  new List<Student>();


while (true)
{
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. View Student");
    Console.WriteLine("3. Delete Student");
    Console.WriteLine("4. Exist");

    string choice = Console.ReadLine() ?? "";

    if (choice == "1")
    {
        Console.Write("Enter Name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Enter Age: ");
        string ageInput = Console.ReadLine() ?? "";
        if (!int.TryParse(Console.ReadLine(), out int age))
        {
            Console.WriteLine("Invalid age!");
            continue;
        }
        Console.Write("Enter Id: ");
        string id = Console.ReadLine() ?? "";

        students.Add(new Student
        {
            Name = name,
            Age = age,
            Id = id
        });


        
        Console.WriteLine("Student added successfully!");
    }
    else if (choice == "2")
    {
        Console.Write("Enter Id: ");
        string id = Console.ReadLine() ?? "";
       if (string.IsNullOrWhiteSpace(id))
        {
            Console.WriteLine("ID cannot be empty!");
            continue;
        }

        if (students.Any(s => s.Id == id))
        {
            Console.WriteLine("ID already exists!");
            continue;
        }
    }
    else if (choice == "3")
    {
        Console.Write("Enter Id: ");
        string idToDelete = Console.ReadLine() ?? "";

        var student = students.Find(s => s.Id == idToDelete);
        if (student != null)
        {
            students.Remove(student);
            Console.WriteLine("Student deleted successfully");
        }
        else
        {
            Console.WriteLine("Student not found");
        }
    }
    else if (choice == "4")
    {
        break;
    }
}
