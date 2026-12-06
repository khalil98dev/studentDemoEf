namespace StudentApp.DAL;

// The entity: EF Core maps this class to the "Students" table.
public class Student
{
    public int Id { get; set; }              // Primary key (auto-increment)
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public int Age { get; set; }
}
