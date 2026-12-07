namespace BadmintonCourtManager;

public partial class MainForm : Form
{
    private readonly Dictionary<string, Form> _pages = [];
    private readonly List<Button> _navigationButtons = [];

    public MainForm()
    {
        InitializeComponent();
        headerDateLabel.Text = DateTime.Today.ToString("dd/MM/yyyy");
        _navigationButtons.AddRange([courtsNavigationButton, invoicesNavigationButton, revenueNavigationButton]);
        courtsNavigationButton.Click += (_, _) => NavigateTo("Quản lý sân");
        invoicesNavigationButton.Click += (_, _) => NavigateTo("Hóa đơn");
        revenueNavigationButton.Click += (_, _) => NavigateTo("Doanh thu");
        headerPanel.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(224, 230, 230));
            e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);
        };
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        NavigateTo("Quản lý sân");
    }

    private void NavigateTo(string pageName)
    {
        foreach (var button in _navigationButtons)
        {
            var isSelected = button.Text.EndsWith(pageName, StringComparison.Ordinal);
            button.BackColor = isSelected
                ? Color.FromArgb(230, 250, 247)
                : Color.White;
            button.ForeColor = isSelected
                ? Color.FromArgb(15, 118, 110)
                : Color.FromArgb(102, 113, 116);
            button.Font = isSelected ? UiPalette.LabelFont : UiPalette.BodyFont;
            button.FlatAppearance.MouseOverBackColor = isSelected
                ? Color.FromArgb(230, 250, 247)
                : Color.FromArgb(244, 246, 247);
        }

        foreach (var cachedPage in _pages.Values)
        {
            cachedPage.Hide();
        }

        if (!_pages.TryGetValue(pageName, out var page) || page.IsDisposed)
        {
            page = pageName switch
            {
                "Hóa đơn" => new InvoiceForm(),
                "Doanh thu" => new RevenueForm(),
                _ => new CourtManagementForm()
            };
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            page.ShowInTaskbar = false;
            _pages[pageName] = page;
            pageHost.Controls.Add(page);
        }

        page.Show();
        page.BringToFront();
    }
}
