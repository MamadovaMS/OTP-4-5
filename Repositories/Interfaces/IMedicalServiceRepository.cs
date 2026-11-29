using Lab4_Polyclinic.Entities;

namespace Lab4_Polyclinic.Repositories.Interfaces;

public interface IMedicalServiceRepository
{
    IEnumerable<MedicalService> ReadAll();
    MedicalService ReadById(int id);
    void Create(MedicalService service);
    void Update(MedicalService service);
    void Delete(int id);
}
