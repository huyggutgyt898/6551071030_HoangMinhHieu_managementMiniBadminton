namespace BadmintonCourtManager;

public partial class InvoiceForm : Form
{
    public InvoiceForm()
    {
        InitializeComponent();
        pageRoot.Resize += (_, _) => pageBody.Width = Math.Max(100, pageRoot.ClientSize.Width - 44);
        exportButton.Click += (_, _) => UiControls.ShowNotConnected(FindForm() ?? this, "Xuất hóa đơn");
        invoiceGrid.CellDoubleClick += InvoiceGrid_CellDoubleClick;

        foreach (var invoice in DemoData.Invoices)
        {
            invoiceGrid.Rows.Add(invoice.Code, invoice.Customer, invoice.Court, invoice.Time, invoice.Amount);
        }

        invoiceGrid.ClearSelection();
        invoiceGrid.CurrentCell = null;
    }

    private void InvoiceGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            new InvoiceDetailsForm(DemoData.Invoices[e.RowIndex]).ShowDialog(FindForm() ?? this);
        }
    }
}
