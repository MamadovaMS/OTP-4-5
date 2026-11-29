using Lab4_Polyclinic.Entities;
using Lab4_Polyclinic.Repositories.Interfaces;

namespace Lab4_Polyclinic.Forms;

public partial class FormTreatmentPlan : Form
{
    private readonly ITreatmentPlanRepository _planRepository;

    public FormTreatmentPlan(
        ITreatmentPlanRepository planRepository,
        IPatientRepository patientRepository,
        IDoctorRepository doctorRepository,
        IMedicalServiceRepository serviceRepository)
    {
        InitializeComponent();
        _planRepository = planRepository;

        comboBoxPatient.DisplayMember = "FullName";
        comboBoxPatient.ValueMember = "Id";
        comboBoxPatient.DataSource = patientRepository.ReadAll().ToList();

        comboBoxDoctor.DisplayMember = "FullName";
        comboBoxDoctor.ValueMember = "Id";
        comboBoxDoctor.DataSource = doctorRepository.ReadAll().ToList();

        dateTimePickerCreated.Value = DateTime.Now;

        var serviceColumn = new DataGridViewComboBoxColumn
        {
            Name = "ServiceId",
            HeaderText = "Услуга",
            DisplayMember = "Name",
            ValueMember = "Id",
            DataSource = serviceRepository.ReadAll().ToList(),
            DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox,
            FlatStyle = FlatStyle.Flat
        };
        var quantityColumn = new DataGridViewTextBoxColumn
        {
            Name = "Quantity",
            HeaderText = "Количество"
        };
        dataGridViewServices.Columns.Add(serviceColumn);
        dataGridViewServices.Columns.Add(quantityColumn);
        dataGridViewServices.DefaultValuesNeeded += (_, e) => e.Row.Cells["Quantity"].Value = 1;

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

        var services = new List<PlanService>();
        foreach (DataGridViewRow row in dataGridViewServices.Rows)
        {
            if (row.IsNewRow)
                continue;

            if (row.Cells["ServiceId"].Value is not int serviceId)
            {
                MessageBox.Show("В каждой строке выберите услугу.");
                return;
            }

            if (!int.TryParse(Convert.ToString(row.Cells["Quantity"].Value), out var quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество услуги должно быть больше нуля.");
                return;
            }

            services.Add(PlanService.CreateEntity(0, 0, serviceId, quantity));
        }

        if (services.Count == 0)
        {
            MessageBox.Show("Добавьте хотя бы одну услугу.");
            return;
        }

        var plan = TreatmentPlan.CreateOperation(0, patientId, doctorId, services);
        _planRepository.Create(plan);
        DialogResult = DialogResult.OK;
        Close();
    }
}
