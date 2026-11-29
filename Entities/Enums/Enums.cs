namespace Lab4_Polyclinic.Entities.Enums
{
    public enum DoctorSpecialty { None = 0, Therapist = 1, Surgeon = 2, Dentist = 3 }

    [Flags]
    public enum ServiceType { None = 0, Diagnostics = 1, Treatment = 2, Surgery = 4, Consultation = 8 }
}