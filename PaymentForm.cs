namespace BadmintonCourtManager;

public partial class PaymentForm : Form
{
    public PaymentForm() : this(DemoData.Courts[1])
    {
    }

    internal PaymentForm(CourtInfo court)
    {
        InitializeComponent();
        Text = $"Thanh toán · Sân {court.Number:00}";
        subtitleLabel.Text = $"Sân {court.Number:00}  ·  Khách: {court.Customer ?? "Khách mẫu"}";
        if (court.Number == 2)
        {
            paymentGrid.Rows.Add("Tiền sân", court.Duration, "84.000 ₫");
            paymentGrid.Rows.Add("Trà đá", "2 × 15.000 ₫", "30.000 ₫");
            paymentGrid.Rows.Add("Ống cầu", "1 × 12.000 ₫", "12.000 ₫");
        }
        else
        {
            paymentGrid.Rows.Add(
                "Tiền sân và dịch vụ",
                $"{court.Duration} · {court.ServiceCount}",
                court.Estimate);
        }

        paymentGrid.ClearSelection();
        paymentGrid.CurrentCell = null;
        totalLabel.Text = $"Tổng cộng     {court.Estimate}";
        completeButton.Click += (_, _) => UiControls.ShowNotConnected(this, "Thanh toán");
        exportButton.Click += (_, _) => UiControls.ShowNotConnected(this, "Xuất hóa đơn");
    }
}
