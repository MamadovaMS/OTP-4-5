namespace Lab4_Polyclinic.Entities;

public class TreatmentPlan
{
    public int Id { get; private set; }
    public int PatientId { get; private set; }
    public int DoctorId { get; private set; }
    public DateTime DateCreated { get; private set; }
    public IEnumerable<PlanService> Services { get; private set; } = new List<PlanService>();

    private TreatmentPlan() { }

    public static TreatmentPlan CreateOperation(
        int id,
        int patientId,
        int doctorId,
        IEnumerable<PlanService> services)
        => CreateOperation(id, patientId, doctorId, DateTime.Now, services);

    public static TreatmentPlan CreateOperation(
        int id,
        int patientId,
        int doctorId,
        DateTime dateCreated,
        IEnumerable<PlanService> services)
    {
        return new TreatmentPlan
        {
            Id = id,
            PatientId = patientId,
            DoctorId = doctorId,
            DateCreated = dateCreated,
            Services = services.ToList()
        };
    }
}
