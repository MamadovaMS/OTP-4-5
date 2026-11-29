using Lab4_Polyclinic.Repositories.Interfaces;
using Unity;

namespace Lab4_Polyclinic.Forms;

public partial class FormDoctors : Form
{
    private readonly IDoctorRepository _repository;
    private readonly IUnityContainer _container;

    public FormDoctors(IDoctorRepository repository, IUnityContainer container)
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
        if (dataGridView.Columns["Specialty"] != null)
            dataGridView.Columns["Specialty"].HeaderText = "Специальность";
    }

    private void OpenCard(int id)
    {
        using var form = _container.Resolve<FormDoctor>();
        form.Id = id;
        if (form.ShowDialog(this) == DialogResult.OK)
            LoadData();
    }

    private void EditSelected()
    {
        if (SelectedId() is not int id)
        {
            MessageBox.Show("Выберите врача в таблице.");
            return;
        }

        OpenCard(id);
    }

    private void DeleteSelected()
    {
        if (SelectedId() is not int id)
        {
            MessageBox.Show("Выберите врача в таблице.");
            return;
        }

        if (MessageBox.Show("Удалить врача?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes)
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
