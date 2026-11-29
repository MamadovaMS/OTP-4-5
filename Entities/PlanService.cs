namespace Lab4_Polyclinic.Entities;

public class PlanService
{
    public int Id { get; private set; }
    public int PlanId { get; private set; }
    public int ServiceId { get; private set; }
    public int Quantity { get; private set; }

    private PlanService() { }

    public static PlanService CreateEntity(int id, int planId, int serviceId, int quantity)
    {
        return new PlanService
        {
            Id = id,
            PlanId = planId,
            ServiceId = serviceId,
            Quantity = quantity
        };
    }
}
