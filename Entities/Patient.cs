namespace Lab4_Polyclinic.Entities;

public class Patient
{
    public int Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;

    private Patient() { }

    public static Patient CreateEntity(int id, string fullName)
    {
        return new Patient
        {
            Id = id,
            FullName = fullName
        };
    }
}
