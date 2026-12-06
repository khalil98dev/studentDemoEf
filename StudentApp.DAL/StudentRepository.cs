namespace StudentApp.DAL;

// Data Access Layer: the ONLY place that talks to the database.
public class StudentRepository
{
    private readonly AppDbContext _db = new();

    public StudentRepository()
    {
        _db.Database.EnsureCreated(); // creates the database + table the first time
    }

    public List<Student> GetAll() => _db.Students.ToList();

    public Student? GetById(int id) => _db.Students.Find(id);

    public void Add(Student student)
    {
        _db.Students.Add(student);
        _db.SaveChanges();
    }

    public void Update(Student student)
    {
        _db.Students.Update(student);
        _db.SaveChanges();
    }

    public void Delete(Student student)
    {
        _db.Students.Remove(student);
        _db.SaveChanges();
    }
}
