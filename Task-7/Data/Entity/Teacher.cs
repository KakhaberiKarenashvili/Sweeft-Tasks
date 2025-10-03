namespace Task_7.Entity;

public class Teacher
{
    public int TeacherId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public string Subject { get; set; } = null!;

    public ICollection<Pupil> Pupils { get; set; } = new List<Pupil>();
}