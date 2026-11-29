using Lab4_Polyclinic.Entities.Enums;

namespace Lab4_Polyclinic.Entities;

public class MedicalService
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public ServiceType Type { get; private set; }

    private MedicalService() { }

    public static MedicalService CreateEntity(int id, string name, ServiceType type)
    {
        return new MedicalService
        {
            Id = id,
            Name = name,
            Type = type
        };
    }
}
