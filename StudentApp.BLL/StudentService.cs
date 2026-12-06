using StudentApp.DAL;

namespace StudentApp.BLL;

public class StudentService
{
    private readonly StudentRepository _repo = new();

    public List<Student> GetAll() => _repo.GetAll();

    public Student? GetById(int id) => _repo.GetById(id);

    public void Add(string name, string email, int age)
    {
        Validate(name, email, age);
        _repo.Add(new Student { Name = name, Email = email, Age = age });
    }

    public void Update(int id, string name, string email, int age)
    {
        var student = _repo.GetById(id) ?? throw new Exception($"Student {id} not found.");
        Validate(name, email, age);

        student.Name = name;
        student.Email = email;
        student.Age = age;
        _repo.Update(student);
    }

    public void Delete(int id)
    {
        var student = _repo.GetById(id) ?? throw new Exception($"Student {id} not found.");
        _repo.Delete(student);
    }

    private static void Validate(string name, string email, int age)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new Exception("Name is required.");
        if (!email.Contains('@')) throw new Exception("Email is not valid.");
        if (age < 5 || age > 100) throw new Exception("Age must be between 5 and 100.");
    }
}
