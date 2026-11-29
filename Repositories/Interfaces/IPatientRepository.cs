using Lab4_Polyclinic.Entities;

namespace Lab4_Polyclinic.Repositories.Interfaces;

public interface IPatientRepository
{
    IEnumerable<Patient> ReadAll();
    Patient ReadById(int id);
    void Create(Patient patient);
    void Update(Patient patient);
    void Delete(int id);
}
