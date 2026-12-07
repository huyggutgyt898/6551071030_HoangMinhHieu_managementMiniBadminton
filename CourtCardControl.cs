using System.ComponentModel;

namespace BadmintonCourtManager;

public partial class CourtCardControl : UserControl
{
    private int _courtNumber = 1;
    private bool _isOccupied;
    private string _customerName = "";
    private string _startTime = "";
    private string _duration = "";
    private string _serviceCount = "";
    private string _estimate = "";

    public CourtCardControl()
    {
        InitializeComponent();
        actionButton.Click += (_, _) =>
            ActionRequested?.Invoke(this, new CourtActionEventArgs(CourtNumber));
        UpdateDisplay();
    }

    public event EventHandler<CourtActionEventArgs>? ActionRequested;

    [Category("Court")]
    [DefaultValue(1)]
    public int CourtNumber
    {
        get => _courtNumber;
        set
        {
            _courtNumber = value;
            UpdateDisplay();
        }
    }

    [Category("Court")]
    [DefaultValue(false)]
    public bool IsOccupied
    {
        get => _isOccupied;
        set
        {
            _isOccupied = value;
            UpdateDisplay();
        }
    }

    [Category("Court")]
    [DefaultValue("")]
    public string CustomerName
    {
        get => _customerName;
        set
        {
            _customerName = value;
            UpdateDisplay();
        }
    }

    [Category("Court")]
    [DefaultValue("")]
    public string StartTime
    {
        get => _startTime;
        set
        {
            _startTime = value;
            UpdateDisplay();
        }
    }

    [Category("Court")]
    [DefaultValue("")]
    public string Duration
    {
        get => _duration;
        set
        {
            _duration = value;
            UpdateDisplay();
        }
    }

    [Category("Court")]
    [DefaultValue("")]
    public string ServiceCount
    {
        get => _serviceCount;
        set
        {
            _serviceCount = value;
            UpdateDisplay();
        }
    }

    [Category("Court")]
    [DefaultValue("")]
    public string Estimate
    {
        get => _estimate;
        set
        {
            _estimate = value;
            UpdateDisplay();
        }
    }

    internal void SetCourt(CourtInfo court)
    {
        CourtNumber = court.Number;
        IsOccupied = court.IsOccupied;
        CustomerName = court.Customer ?? "";
        StartTime = court.StartTime ?? "";
        Duration = court.Duration ?? "";
        ServiceCount = court.ServiceCount ?? "";
        Estimate = court.Estimate ?? "";
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (courtNumberLabel == null)
        {
            return;
        }

        courtNumberLabel.Text = $"Sân {CourtNumber:00}";
        statusLabel.Text = IsOccupied ? "Đang chơi" : "Trống";
        statusLabel.BackColor = IsOccupied
            ? Color.FromArgb(230, 250, 247)
            : Color.FromArgb(236, 253, 245);
        statusLabel.ForeColor = IsOccupied
            ? Color.FromArgb(15, 118, 110)
            : Color.FromArgb(0, 122, 85);
        customerLabel.Text = IsOccupied
            ? CustomerName
            : "Sẵn sàng nhận khách";
        customerLabel.ForeColor = IsOccupied
            ? Color.FromArgb(35, 43, 45)
            : Color.FromArgb(102, 113, 116);
        detailsLabel.Text = IsOccupied
            ? $"{Duration}  ·  Bắt đầu {StartTime}  ·  {ServiceCount}"
            : "";
        detailsLabel.Visible = IsOccupied;
        actionButton.Text = IsOccupied ? "Chi tiết phiên chơi" : "Nhận sân";
    }
}

public sealed class CourtActionEventArgs(int courtNumber) : EventArgs
{
    public int CourtNumber { get; } = courtNumber;
}
