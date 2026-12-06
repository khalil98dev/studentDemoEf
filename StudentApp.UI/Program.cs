using StudentApp.BLL;

//this like course 19 we use for exemple clsPerson, its the same just we name it as StudentService
var service = new StudentService();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== Student Manager =====");
    Console.WriteLine("1. List students");
    Console.WriteLine("2. Add student");
    Console.WriteLine("3. Update student");
    Console.WriteLine("4. Delete student");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");

    try
    {
        switch (Console.ReadLine())
        {
            case "1":
                foreach (var s in service.GetAll())
                    Console.WriteLine($"{s.Id}. {s.Name} | {s.Email} | Age {s.Age}");
                break;

            case "2":
                service.Add(Ask("Name"), Ask("Email"), int.Parse(Ask("Age")));
                Console.WriteLine("Student added.");
                break;

            case "3":
                int id = int.Parse(Ask("Id to update"));
                service.Update(id, Ask("New name"), Ask("New email"), int.Parse(Ask("New age")));
                Console.WriteLine("Student updated.");
                break;

            case "4":
                service.Delete(int.Parse(Ask("Id to delete")));
                Console.WriteLine("Student deleted.");
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

static string Ask(string label)
{
    Console.Write($"{label}: ");
    return Console.ReadLine() ?? "";
}
