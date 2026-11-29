using Lab4_Polyclinic.Entities;

namespace Lab4_Polyclinic.Repositories.Interfaces;

public interface IDoctorRepository
{
    IEnumerable<Doctor> ReadAll();
    Doctor ReadById(int id);
    void Create(Doctor doctor);
    void Update(Doctor doctor);
    void Delete(int id);
}
