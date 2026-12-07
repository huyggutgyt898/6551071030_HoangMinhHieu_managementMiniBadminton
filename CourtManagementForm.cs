namespace BadmintonCourtManager;

public partial class CourtManagementForm : Form
{
    public CourtManagementForm()
    {
        InitializeComponent();
        pageRoot.Resize += (_, _) => pageBody.Width = Math.Max(100, pageRoot.ClientSize.Width - 44);
        InitializeCourtCards();

        checkInButton.Click += (_, _) =>
        {
            var freeCourt = DemoData.Courts.FirstOrDefault(court => !court.IsOccupied)?.Number ?? 1;
            new CheckInForm(freeCourt).ShowDialog(FindForm() ?? this);
        };

    }

    private void InitializeCourtCards()
    {
        foreach (var court in DemoData.Courts)
        {
            var card = new CourtCardControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                Name = $"courtCard{court.Number:00}"
            };
            card.SetCourt(court);
            card.ActionRequested += CourtCard_ActionRequested;
            courtGrid.Controls.Add(card, (court.Number - 1) % 3, (court.Number - 1) / 3);
        }
    }

    private void CourtCard_ActionRequested(object? sender, CourtActionEventArgs e)
    {
        var court = DemoData.Courts.First(item => item.Number == e.CourtNumber);
        var owner = FindForm() ?? this;
        if (court.IsOccupied)
        {
            new CourtDetailsForm(court).ShowDialog(owner);
        }
        else
        {
            new CheckInForm(court.Number).ShowDialog(owner);
        }
    }

}
