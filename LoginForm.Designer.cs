namespace StudentManagementSystem;

partial class LoginForm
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
        Text = "Student Management System | Sign in";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(860, 640);
        Size = new Size(1000, 680);
        BackColor = Color.FromArgb(243, 245, 250);
        Font = new Font("Segoe UI", 9.5F);
        DoubleBuffered = true;
        Name = "LoginForm";
        ResumeLayout(false);
    }

    #endregion
}
