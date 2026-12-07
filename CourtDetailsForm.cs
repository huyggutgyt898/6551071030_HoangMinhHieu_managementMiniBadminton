namespace BadmintonCourtManager;

public partial class CourtDetailsForm : Form
{
    public CourtDetailsForm() : this(DemoData.Courts.First(court => court.IsOccupied))
    {
    }

    internal CourtDetailsForm(CourtInfo court)
    {
        InitializeComponent();
        Text = $"Chi tiết · Sân {court.Number:00}";
        titleLabel.Text = $"Sân {court.Number:00} · Đang chơi";
        detailsLabel.Text = $"{court.Customer}  ·  Bắt đầu {court.StartTime}  ·  {court.Duration}";
        subtotalLabel.Text = $"Tạm tính: {court.Estimate}";
        servicesGrid.Rows.Add("Trà đá", "2", "30.000 ₫");
        servicesGrid.Rows.Add("Ống cầu", "1", "12.000 ₫");
        servicesGrid.ClearSelection();
        servicesGrid.CurrentCell = null;
        addServiceButton.Click += (_, _) => new AddServiceForm().ShowDialog(this);
        paymentButton.Click += (_, _) => new PaymentForm(court).ShowDialog(this);
        closeButton.Click += (_, _) => Close();
    }
}
