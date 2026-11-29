namespace Lab4_Polyclinic.Forms;

partial class FormPatient
{
    private System.ComponentModel.IContainer components = null;
    private Label labelFullName;
    private TextBox textBoxFullName;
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
        this.buttonSave = new Button();
        this.SuspendLayout();

        this.labelFullName.AutoSize = true;
        this.labelFullName.Location = new Point(12, 18);
        this.labelFullName.Text = "ФИО";

        this.textBoxFullName.Location = new Point(120, 15);
        this.textBoxFullName.Name = "textBoxFullName";
        this.textBoxFullName.Size = new Size(270, 23);

        this.buttonSave.Location = new Point(120, 60);
        this.buttonSave.Name = "buttonSave";
        this.buttonSave.Size = new Size(160, 32);
        this.buttonSave.Text = "Сохранить";

        this.AcceptButton = this.buttonSave;
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(414, 121);
        this.Controls.Add(this.labelFullName);
        this.Controls.Add(this.textBoxFullName);
        this.Controls.Add(this.buttonSave);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "FormPatient";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Пациент";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
