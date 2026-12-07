namespace BadmintonCourtManager;

public partial class InvoiceDetailsForm : Form
{
    public InvoiceDetailsForm() : this(DemoData.Invoices[0])
    {
    }

    internal InvoiceDetailsForm(InvoiceInfo invoice)
    {
        InitializeComponent();
        Text = $"Hóa đơn {invoice.Code}";
        codeLabel.Text = invoice.Code;
        customerValueLabel.Text = invoice.Customer;
        courtValueLabel.Text = invoice.Court;
        timeValueLabel.Text = invoice.Time;
        totalLabel.Text = $"Tổng tiền     {invoice.Amount}";
        exportButton.Click += (_, _) => UiControls.ShowNotConnected(this, "Xuất hóa đơn");
    }
}
