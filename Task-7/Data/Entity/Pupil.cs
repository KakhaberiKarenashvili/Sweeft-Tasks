namespace Task_7.Entity;

public class Pupil
{
    public int PupilId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public string Class { get; set; } = null!;

    public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}