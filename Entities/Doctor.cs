using Lab4_Polyclinic.Entities.Enums;

namespace Lab4_Polyclinic.Entities;

public class Doctor
{
    public int Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public DoctorSpecialty Specialty { get; private set; }

    private Doctor() { }

    public static Doctor CreateEntity(int id, string fullName, DoctorSpecialty specialty)
    {
        return new Doctor
        {
            Id = id,
            FullName = fullName,
            Specialty = specialty
        };
    }
}
