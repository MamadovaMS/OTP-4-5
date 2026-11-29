using Lab4_Polyclinic.Entities;

namespace Lab4_Polyclinic.Repositories.Interfaces;

public interface ITreatmentPlanRepository
{
    IEnumerable<TreatmentPlan> Read();
    void Create(TreatmentPlan plan);
    void Delete(int id);
}
