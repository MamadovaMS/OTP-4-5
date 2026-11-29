using Unity;

namespace Lab4_Polyclinic.Forms;

public partial class FormPolyclinic : Form
{
    private readonly IUnityContainer _container;

    public FormPolyclinic(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));

        menuPatients.Click += (_, _) => Open<FormPatients>();
        menuDoctors.Click += (_, _) => Open<FormDoctors>();
        menuServices.Click += (_, _) => Open<FormMedicalServices>();
        menuAppointments.Click += (_, _) => Open<FormAppointments>();
        menuPlans.Click += (_, _) => Open<FormTreatmentPlans>();
    }

    private void Open<TForm>() where TForm : Form
    {
        try
        {
            _container.Resolve<TForm>().ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
