using Lab4_Polyclinic.Entities;
using Lab4_Polyclinic.Entities.Enums;
using Lab4_Polyclinic.Repositories.Interfaces;

namespace Lab4_Polyclinic.Forms;

public partial class FormMedicalService : Form
{
    private readonly IMedicalServiceRepository _repository;

    public int Id { private get; set; }

    public FormMedicalService(IMedicalServiceRepository repository)
    {
        InitializeComponent();
        _repository = repository;
        foreach (var type in Enum.GetValues<ServiceType>())
        {
            if (type != ServiceType.None)
                checkedListBoxType.Items.Add(type);
        }

        buttonSave.Click += (_, _) => Save();
        Load += (_, _) => LoadCard();
    }

    private void LoadCard()
    {
        if (Id == 0)
            return;

        var service = _repository.ReadById(Id);
        textBoxName.Text = service.Name;
        for (var i = 0; i < checkedListBoxType.Items.Count; i++)
        {
            var type = (ServiceType)checkedListBoxType.Items[i];
            checkedListBoxType.SetItemChecked(i, service.Type.HasFlag(type));
        }
    }

    private void Save()
    {
        var name = textBoxName.Text.Trim();
        if (name.Length == 0)
        {
            MessageBox.Show("Введите название услуги.");
            return;
        }

        ServiceType type = ServiceType.None;
        foreach (ServiceType item in checkedListBoxType.CheckedItems)
            type |= item;

        if (type == ServiceType.None)
        {
            MessageBox.Show("Отметьте хотя бы один тип услуги.");
            return;
        }

        var service = MedicalService.CreateEntity(Id, name, type);
        if (Id == 0)
            _repository.Create(service);
        else
            _repository.Update(service);

        DialogResult = DialogResult.OK;
        Close();
    }
}
