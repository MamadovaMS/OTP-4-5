namespace Lab4_Polyclinic.Forms;

partial class FormPolyclinic
{
    private System.ComponentModel.IContainer components = null;
    private MenuStrip menuStrip;
    private ToolStripMenuItem menuDirectories;
    private ToolStripMenuItem menuPatients;
    private ToolStripMenuItem menuDoctors;
    private ToolStripMenuItem menuServices;
    private ToolStripMenuItem menuOperations;
    private ToolStripMenuItem menuAppointments;
    private ToolStripMenuItem menuPlans;
    private ToolStripMenuItem menuReports;
    private Label labelHint;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.menuStrip = new MenuStrip();
        this.menuDirectories = new ToolStripMenuItem();
        this.menuPatients = new ToolStripMenuItem();
        this.menuDoctors = new ToolStripMenuItem();
        this.menuServices = new ToolStripMenuItem();
        this.menuOperations = new ToolStripMenuItem();
        this.menuAppointments = new ToolStripMenuItem();
        this.menuPlans = new ToolStripMenuItem();
        this.menuReports = new ToolStripMenuItem();
        this.labelHint = new Label();
        this.menuStrip.SuspendLayout();
        this.SuspendLayout();

        this.menuPatients.Text = "Пациенты";
        this.menuDoctors.Text = "Врачи";
        this.menuServices.Text = "Услуги";
        this.menuDirectories.Text = "Справочники";
        this.menuDirectories.DropDownItems.AddRange(new ToolStripItem[]
        {
            this.menuPatients, this.menuDoctors, this.menuServices
        });

        this.menuAppointments.Text = "Приёмы";
        this.menuPlans.Text = "Планы лечения";
        this.menuOperations.Text = "Операции";
        this.menuOperations.DropDownItems.AddRange(new ToolStripItem[]
        {
            this.menuAppointments, this.menuPlans
        });

        this.menuReports.Text = "Отчеты";

        this.menuStrip.Items.AddRange(new ToolStripItem[]
        {
            this.menuDirectories, this.menuOperations, this.menuReports
        });
        this.menuStrip.Location = new Point(0, 0);
        this.menuStrip.Name = "menuStrip";
        this.menuStrip.Size = new Size(800, 24);
        this.menuStrip.TabIndex = 0;

        this.labelHint.AutoSize = true;
        this.labelHint.Location = new Point(24, 48);
        this.labelHint.Name = "labelHint";
        this.labelHint.Text = "Откройте справочник или операцию в меню сверху.";

        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(800, 450);
        this.Controls.Add(this.labelHint);
        this.Controls.Add(this.menuStrip);
        this.MainMenuStrip = this.menuStrip;
        this.Name = "FormPolyclinic";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Поликлиника";
        this.menuStrip.ResumeLayout(false);
        this.menuStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
