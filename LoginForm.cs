namespace BadmintonCourtManager;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        signInButton.Click += SignInButton_Click;
        googleButton.Click += (_, _) => ShowNotConnected("Đăng nhập Google");
        forgotPasswordLink.Click += (_, _) => ShowNotConnected("Khôi phục mật khẩu");
    }

    private void SignInButton_Click(object? sender, EventArgs e)
    {
        Hide();
        var main = new MainForm();
        main.FormClosed += (_, _) => Close();
        main.Show();
    }

    private void ShowNotConnected(string feature)
    {
        MessageBox.Show(
            this,
            $"{feature} chưa được kết nối trong bản giao diện mẫu.",
            "Chưa kết nối",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
