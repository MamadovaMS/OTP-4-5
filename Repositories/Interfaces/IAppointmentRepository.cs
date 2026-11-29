using Lab4_Polyclinic.Entities;

namespace Lab4_Polyclinic.Repositories.Interfaces;

public interface IAppointmentRepository
{
    IEnumerable<Appointment> Read(int? patientId = null, int? doctorId = null);
    void Create(Appointment appointment);
}
