namespace Lab4_Polyclinic.Forms;

partial class FormDoctor
{
    private System.ComponentModel.IContainer components = null;
    private Label labelFullName;
    private TextBox textBoxFullName;
    private Label labelSpecialty;
    private ComboBox comboBoxSpecialty;
    private Button buttonSave;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.labelFullName = new Label();
        this.textBoxFullName = new TextBox();
        this.labelSpecialty = new Label();
        this.comboBoxSpecialty = new ComboBox();
        this.buttonSave = new Button();
        this.SuspendLayout();

        this.labelFullName.AutoSize = true;
        this.labelFullName.Location = new Point(12, 18);
        this.labelFullName.Text = "ФИО";

        this.textBoxFullName.Location = new Point(140, 15);
        this.textBoxFullName.Size = new Size(270, 23);

        this.labelSpecialty.AutoSize = true;
        this.labelSpecialty.Location = new Point(12, 58);
        this.labelSpecialty.Text = "Специальность";

        this.comboBoxSpecialty.DropDownStyle = ComboBoxStyle.DropDownList;
        this.comboBoxSpecialty.Location = new Point(140, 55);
        this.comboBoxSpecialty.Size = new Size(270, 23);

        this.buttonSave.Location = new Point(140, 100);
        this.buttonSave.Size = new Size(160, 32);
        this.buttonSave.Text = "Сохранить";

        this.AcceptButton = this.buttonSave;
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(434, 161);
        this.Controls.Add(this.labelFullName);
        this.Controls.Add(this.textBoxFullName);
        this.Controls.Add(this.labelSpecialty);
        this.Controls.Add(this.comboBoxSpecialty);
        this.Controls.Add(this.buttonSave);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "FormDoctor";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Врач";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
