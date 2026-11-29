using Lab4_Polyclinic.Entities;
using Lab4_Polyclinic.Repositories.Interfaces;

namespace Lab4_Polyclinic.Forms;

public partial class FormAppointment : Form
{
    private readonly IAppointmentRepository _repository;

    public FormAppointment(
        IAppointmentRepository repository,
        IPatientRepository patientRepository,
        IDoctorRepository doctorRepository)
    {
        InitializeComponent();
        _repository = repository;

        comboBoxPatient.DisplayMember = "FullName";
        comboBoxPatient.ValueMember = "Id";
        comboBoxPatient.DataSource = patientRepository.ReadAll().ToList();

        comboBoxDoctor.DisplayMember = "FullName";
        comboBoxDoctor.ValueMember = "Id";
        comboBoxDoctor.DataSource = doctorRepository.ReadAll().ToList();

        dateTimePickerDate.Value = DateTime.Now;
        buttonSave.Click += (_, _) => Save();
    }

    private void Save()
    {
        if (comboBoxPatient.SelectedValue is not int patientId)
        {
            MessageBox.Show("Выберите пациента.");
            return;
        }

        if (comboBoxDoctor.SelectedValue is not int doctorId)
        {
            MessageBox.Show("Выберите врача.");
            return;
        }

        var appointment = Appointment.CreateOperation(0, patientId, doctorId);
        _repository.Create(appointment);
        DialogResult = DialogResult.OK;
        Close();
    }
}
