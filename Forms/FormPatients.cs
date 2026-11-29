using Lab4_Polyclinic.Repositories.Interfaces;
using Unity;

namespace Lab4_Polyclinic.Forms;

public partial class FormPatients : Form
{
    private readonly IPatientRepository _repository;
    private readonly IUnityContainer _container;

    public FormPatients(IPatientRepository repository, IUnityContainer container)
    {
        InitializeComponent();
        _repository = repository;
        _container = container;
        buttonAdd.Click += (_, _) => OpenCard(0);
        buttonEdit.Click += (_, _) => EditSelected();
        buttonDelete.Click += (_, _) => DeleteSelected();
        Load += (_, _) => LoadData();
    }

    private void LoadData()
    {
        dataGridView.DataSource = _repository.ReadAll().ToList();
        if (dataGridView.Columns["Id"] != null)
            dataGridView.Columns["Id"].HeaderText = "Номер";
        if (dataGridView.Columns["FullName"] != null)
            dataGridView.Columns["FullName"].HeaderText = "ФИО";
    }

    private void OpenCard(int id)
    {
        using var form = _container.Resolve<FormPatient>();
        form.Id = id;
        if (form.ShowDialog(this) == DialogResult.OK)
            LoadData();
    }

    private void EditSelected()
    {
        if (SelectedId() is not int id)
        {
            MessageBox.Show("Выберите пациента в таблице.");
            return;
        }

        OpenCard(id);
    }

    private void DeleteSelected()
    {
        if (SelectedId() is not int id)
        {
            MessageBox.Show("Выберите пациента в таблице.");
            return;
        }

        if (MessageBox.Show("Удалить пациента?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        _repository.Delete(id);
        LoadData();
    }

    private int? SelectedId()
    {
        if (dataGridView.CurrentRow == null)
            return null;
        return dataGridView.CurrentRow.Cells["Id"].Value is int id ? id : null;
    }
}
