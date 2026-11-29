namespace Lab4_Polyclinic.Forms;

partial class FormAppointment
{
    private System.ComponentModel.IContainer components = null;
    private Label labelPatient;
    private ComboBox comboBoxPatient;
    private Label labelDoctor;
    private ComboBox comboBoxDoctor;
    private Label labelDate;
    private DateTimePicker dateTimePickerDate;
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
        this.dateTimePickerDate = new DateTimePicker();
        this.buttonSave = new Button();
        this.SuspendLayout();

        this.labelPatient.AutoSize = true;
        this.labelPatient.Location = new Point(12, 18);
        this.labelPatient.Text = "Пациент";

        this.comboBoxPatient.DropDownStyle = ComboBoxStyle.DropDownList;
        this.comboBoxPatient.Location = new Point(140, 15);
        this.comboBoxPatient.Size = new Size(270, 23);

        this.labelDoctor.AutoSize = true;
        this.labelDoctor.Location = new Point(12, 58);
        this.labelDoctor.Text = "Врач";

        this.comboBoxDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
        this.comboBoxDoctor.Location = new Point(140, 55);
        this.comboBoxDoctor.Size = new Size(270, 23);

        this.labelDate.AutoSize = true;
        this.labelDate.Location = new Point(12, 98);
        this.labelDate.Text = "Дата";

        this.dateTimePickerDate.Enabled = false;
        this.dateTimePickerDate.Location = new Point(140, 95);
        this.dateTimePickerDate.Size = new Size(270, 23);

        this.buttonSave.Location = new Point(140, 140);
        this.buttonSave.Size = new Size(160, 32);
        this.buttonSave.Text = "Сохранить";

        this.AcceptButton = this.buttonSave;
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(434, 201);
        this.Controls.Add(this.labelPatient);
        this.Controls.Add(this.comboBoxPatient);
        this.Controls.Add(this.labelDoctor);
        this.Controls.Add(this.comboBoxDoctor);
        this.Controls.Add(this.labelDate);
        this.Controls.Add(this.dateTimePickerDate);
        this.Controls.Add(this.buttonSave);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "FormAppointment";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Приём";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
