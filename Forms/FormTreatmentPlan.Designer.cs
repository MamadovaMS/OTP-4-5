namespace Lab4_Polyclinic.Forms;

partial class FormTreatmentPlan
{
    private System.ComponentModel.IContainer components = null;
    private Label labelPatient;
    private ComboBox comboBoxPatient;
    private Label labelDoctor;
    private ComboBox comboBoxDoctor;
    private Label labelDate;
    private DateTimePicker dateTimePickerCreated;
    private DataGridView dataGridViewServices;
    private Button buttonSave;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.labelPatient = new Label();
        this.comboBoxPatient = new ComboBox();
        this.labelDoctor = new Label();
        this.comboBoxDoctor = new ComboBox();
        this.labelDate = new Label();
        this.dateTimePickerCreated = new DateTimePicker();
        this.dataGridViewServices = new DataGridView();
        this.buttonSave = new Button();
        ((System.ComponentModel.ISupportInitialize)this.dataGridViewServices).BeginInit();
        this.SuspendLayout();

        this.labelPatient.AutoSize = true;
        this.labelPatient.Location = new Point(12, 18);
        this.labelPatient.Text = "Пациент";

        this.comboBoxPatient.DropDownStyle = ComboBoxStyle.DropDownList;
        this.comboBoxPatient.Location = new Point(140, 15);
        this.comboBoxPatient.Size = new Size(520, 23);

        this.labelDoctor.AutoSize = true;
        this.labelDoctor.Location = new Point(12, 58);
        this.labelDoctor.Text = "Врач";

        this.comboBoxDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
        this.comboBoxDoctor.Location = new Point(140, 55);
        this.comboBoxDoctor.Size = new Size(520, 23);

        this.labelDate.AutoSize = true;
        this.labelDate.Location = new Point(12, 98);
        this.labelDate.Text = "Дата";

        this.dateTimePickerCreated.Enabled = false;
        this.dateTimePickerCreated.Location = new Point(140, 95);
        this.dateTimePickerCreated.Size = new Size(200, 23);

        this.dataGridViewServices.AllowUserToAddRows = true;
        this.dataGridViewServices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.dataGridViewServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dataGridViewServices.Location = new Point(12, 140);
        this.dataGridViewServices.RowHeadersVisible = false;
        this.dataGridViewServices.Size = new Size(676, 280);

        this.buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this.buttonSave.Location = new Point(12, 436);
        this.buttonSave.Size = new Size(160, 32);
        this.buttonSave.Text = "Сохранить";

        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(700, 481);
        this.Controls.Add(this.labelPatient);
        this.Controls.Add(this.comboBoxPatient);
        this.Controls.Add(this.labelDoctor);
        this.Controls.Add(this.comboBoxDoctor);
        this.Controls.Add(this.labelDate);
        this.Controls.Add(this.dateTimePickerCreated);
        this.Controls.Add(this.dataGridViewServices);
        this.Controls.Add(this.buttonSave);
        this.MinimizeBox = false;
        this.Name = "FormTreatmentPlan";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "План лечения";
        ((System.ComponentModel.ISupportInitialize)this.dataGridViewServices).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
