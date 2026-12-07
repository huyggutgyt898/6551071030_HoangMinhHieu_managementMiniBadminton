namespace BadmintonCourtManager;

public partial class CheckInForm : Form
{
    public CheckInForm() : this(1)
    {
    }

    public CheckInForm(int courtNumber)
    {
        InitializeComponent();
        Text = $"Nhận sân {courtNumber:00}";
        titleLabel.Text = Text;
        courtComboBox.Items[0] = $"Sân {courtNumber:00}";
        courtComboBox.SelectedIndex = 0;
        acceptButton.Click += (_, _) => UiControls.ShowNotConnected(this, "Nhận sân");
        closeButton.Click += (_, _) => Close();
    }
}
