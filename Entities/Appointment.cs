namespace Lab4_Polyclinic.Entities;

public class Appointment
{
    public int Id { get; private set; }
    public int PatientId { get; private set; }
    public int DoctorId { get; private set; }
    public DateTime AppointmentDate { get; private set; }

    private Appointment() { }

    public static Appointment CreateOperation(int id, int patientId, int doctorId)
        => CreateOperation(id, patientId, doctorId, DateTime.Now);

    public static Appointment CreateOperation(int id, int patientId, int doctorId, DateTime appointmentDate)
    {
        return new Appointment
        {
            Id = id,
            PatientId = patientId,
            DoctorId = doctorId,
            AppointmentDate = appointmentDate
        };
    }
}
