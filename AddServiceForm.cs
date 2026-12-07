namespace BadmintonCourtManager;

public partial class AddServiceForm : Form
{
    public AddServiceForm()
    {
        InitializeComponent();
        addButton.Click += (_, _) => UiControls.ShowNotConnected(this, "Thêm dịch vụ");
        closeButton.Click += (_, _) => Close();
    }
}
