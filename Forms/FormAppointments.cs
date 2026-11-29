using Lab4_Polyclinic.Repositories.Interfaces;
using Unity;

namespace Lab4_Polyclinic.Forms;

public partial class FormAppointments : Form
{
    private readonly IAppointmentRepository _repository;
    private readonly IUnityContainer _container;

    public FormAppointments(IAppointmentRepository repository, IUnityContainer container)
    {
        InitializeComponent();
        _repository = repository;
        _container = container;
        buttonAdd.Click += (_, _) => OpenCard();
        Load += (_, _) => LoadData();
    }

    private void LoadData()
    {
        dataGridView.DataSource = _repository.Read()
            .Select(appointment => new
            {
                appointment.Id,
                Пациент = appointment.PatientId,
                Врач = appointment.DoctorId,
                Дата = appointment.AppointmentDate
            })
            .ToList();

        if (dataGridView.Columns["Id"] != null)
            dataGridView.Columns["Id"].HeaderText = "Номер";
    }

    private void OpenCard()
    {
        using var form = _container.Resolve<FormAppointment>();
        if (form.ShowDialog(this) == DialogResult.OK)
            LoadData();
    }
}
