namespace Lab4_Polyclinic.Forms;

partial class FormMedicalService
{
    private System.ComponentModel.IContainer components = null;
    private Label labelName;
    private TextBox textBoxName;
    private Label labelType;
    private CheckedListBox checkedListBoxType;
    private Button buttonSave;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.labelName = new Label();
        this.textBoxName = new TextBox();
        this.labelType = new Label();
        this.checkedListBoxType = new CheckedListBox();
        this.buttonSave = new Button();
        this.SuspendLayout();

        this.labelName.AutoSize = true;
        this.labelName.Location = new Point(12, 18);
        this.labelName.Text = "Название";

        this.textBoxName.Location = new Point(120, 15);
        this.textBoxName.Size = new Size(270, 23);

        this.labelType.AutoSize = true;
        this.labelType.Location = new Point(12, 58);
        this.labelType.Text = "Тип";

        this.checkedListBoxType.CheckOnClick = true;
        this.checkedListBoxType.Location = new Point(120, 55);
        this.checkedListBoxType.Size = new Size(270, 130);

        this.buttonSave.Location = new Point(120, 200);
        this.buttonSave.Size = new Size(160, 32);
        this.buttonSave.Text = "Сохранить";

        this.AcceptButton = this.buttonSave;
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(414, 251);
        this.Controls.Add(this.labelName);
        this.Controls.Add(this.textBoxName);
        this.Controls.Add(this.labelType);
        this.Controls.Add(this.checkedListBoxType);
        this.Controls.Add(this.buttonSave);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "FormMedicalService";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Услуга";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
