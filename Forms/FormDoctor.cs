using Lab4_Polyclinic.Entities;
using Lab4_Polyclinic.Entities.Enums;
using Lab4_Polyclinic.Repositories.Interfaces;

namespace Lab4_Polyclinic.Forms;

public partial class FormDoctor : Form
{
    private readonly IDoctorRepository _repository;

    public int Id { private get; set; }

    public FormDoctor(IDoctorRepository repository)
    {
        InitializeComponent();
        _repository = repository;
        comboBoxSpecialty.DataSource = Enum.GetValues<DoctorSpecialty>()
            .Where(specialty => specialty != DoctorSpecialty.None)
            .ToList();
        buttonSave.Click += (_, _) => Save();
        Load += (_, _) => LoadCard();
    }

    private void LoadCard()
    {
        if (Id == 0)
            return;

        var doctor = _repository.ReadById(Id);
        textBoxFullName.Text = doctor.FullName;
        comboBoxSpecialty.SelectedItem = doctor.Specialty;
    }

    private void Save()
    {
        var name = textBoxFullName.Text.Trim();
        if (name.Length == 0)
        {
            MessageBox.Show("Введите ФИО врача.");
            return;
        }

        if (comboBoxSpecialty.SelectedItem is not DoctorSpecialty specialty)
        {
            MessageBox.Show("Выберите специальность.");
            return;
        }

        var doctor = Doctor.CreateEntity(Id, name, specialty);
        if (Id == 0)
            _repository.Create(doctor);
        else
            _repository.Update(doctor);

        DialogResult = DialogResult.OK;
        Close();
    }
}
