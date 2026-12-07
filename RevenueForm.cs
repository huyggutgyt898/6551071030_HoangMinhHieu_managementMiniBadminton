namespace BadmintonCourtManager;

public partial class RevenueForm : Form
{
    public RevenueForm()
    {
        InitializeComponent();
        pageRoot.Resize += (_, _) => pageBody.Width = Math.Max(100, pageRoot.ClientSize.Width - 44);

        foreach (var invoice in DemoData.Invoices)
        {
            revenueGrid.Rows.Add(invoice.Code, invoice.Customer, invoice.Court, invoice.Time, invoice.Amount);
        }

        revenueGrid.ClearSelection();
        revenueGrid.CurrentCell = null;
    }

    private void metricValue1_Click(object sender, EventArgs e)
    {

    }
}
