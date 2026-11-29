using Lab4_Polyclinic.Repositories.Interfaces;
using Unity;

namespace Lab4_Polyclinic.Forms;

public partial class FormTreatmentPlans : Form
{
    private readonly ITreatmentPlanRepository _repository;
    private readonly IUnityContainer _container;

    public FormTreatmentPlans(ITreatmentPlanRepository repository, IUnityContainer container)
    {
        InitializeComponent();
        _repository = repository;
        _container = container;
        buttonAdd.Click += (_, _) => OpenCard();
        buttonDelete.Click += (_, _) => DeleteSelected();
        Load += (_, _) => LoadData();
    }

    private void LoadData()
    {
        dataGridView.DataSource = _repository.Read()
            .Select(plan => new
            {
                plan.Id,
                Пациент = plan.PatientId,
                Врач = plan.DoctorId,
                Дата = plan.DateCreated
            })
            .ToList();

        if (dataGridView.Columns["Id"] != null)
            dataGridView.Columns["Id"].HeaderText = "Номер";
    }

    private void OpenCard()
    {
        using var form = _container.Resolve<FormTreatmentPlan>();
        if (form.ShowDialog(this) == DialogResult.OK)
            LoadData();
    }

    private void DeleteSelected()
    {
        if (dataGridView.CurrentRow?.Cells["Id"].Value is not int id)
        {
            MessageBox.Show("Выберите план лечения в таблице.");
            return;
        }

        if (MessageBox.Show("Удалить план лечения?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        _repository.Delete(id);
        LoadData();
    }
}
