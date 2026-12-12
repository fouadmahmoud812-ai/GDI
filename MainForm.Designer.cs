namespace StudentManagementSystem;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        SuspendLayout();
        Text = "Student Management System";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1100, 720);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(243, 245, 250);
        Font = new Font("Segoe UI", 9.5F);
        DoubleBuffered = true;
        Name = "MainForm";
        ResumeLayout(false);
    }

    #endregion
}
