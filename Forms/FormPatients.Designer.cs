namespace Lab4_Polyclinic.Forms;

partial class FormPatients
{
    private System.ComponentModel.IContainer components = null;
    private DataGridView dataGridView;
    private Button buttonAdd;
    private Button buttonEdit;
    private Button buttonDelete;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.dataGridView = new DataGridView();
        this.buttonAdd = new Button();
        this.buttonEdit = new Button();
        this.buttonDelete = new Button();
        ((System.ComponentModel.ISupportInitialize)this.dataGridView).BeginInit();
        this.SuspendLayout();

        this.dataGridView.AllowUserToAddRows = false;
        this.dataGridView.AllowUserToDeleteRows = false;
        this.dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dataGridView.Location = new Point(12, 12);
        this.dataGridView.MultiSelect = false;
        this.dataGridView.Name = "dataGridView";
        this.dataGridView.ReadOnly = true;
        this.dataGridView.RowHeadersVisible = false;
        this.dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dataGridView.Size = new Size(760, 390);

        this.buttonAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this.buttonAdd.Location = new Point(12, 416);
        this.buttonAdd.Name = "buttonAdd";
        this.buttonAdd.Size = new Size(120, 32);
        this.buttonAdd.Text = "Добавить";

        this.buttonEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this.buttonEdit.Location = new Point(144, 416);
        this.buttonEdit.Name = "buttonEdit";
        this.buttonEdit.Size = new Size(120, 32);
        this.buttonEdit.Text = "Изменить";

        this.buttonDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this.buttonDelete.Location = new Point(276, 416);
        this.buttonDelete.Name = "buttonDelete";
        this.buttonDelete.Size = new Size(120, 32);
        this.buttonDelete.Text = "Удалить";

        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(784, 461);
        this.Controls.Add(this.dataGridView);
        this.Controls.Add(this.buttonAdd);
        this.Controls.Add(this.buttonEdit);
        this.Controls.Add(this.buttonDelete);
        this.Name = "FormPatients";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Пациенты";
        ((System.ComponentModel.ISupportInitialize)this.dataGridView).EndInit();
        this.ResumeLayout(false);
    }
}
