using System.Drawing;
using System.Windows.Forms;

namespace BadmintonCourtManager;

internal enum ButtonKind
{
    Primary,
    Outline,
    Secondary,
    Ghost
}

internal static class UiPalette
{
    internal static readonly Color Page = Color.FromArgb(245, 247, 247);
    internal static readonly Color Surface = Color.White;
    internal static readonly Color Text = Color.FromArgb(35, 43, 45);
    internal static readonly Color Muted = Color.FromArgb(102, 113, 116);
    internal static readonly Color Border = Color.FromArgb(224, 230, 230);
    internal static readonly Color Accent = Color.FromArgb(13, 148, 136);
    internal static readonly Color AccentDark = Color.FromArgb(15, 118, 110);
    internal static readonly Color AccentLight = Color.FromArgb(230, 250, 247);
    internal static readonly Color Success = Color.FromArgb(0, 122, 85);
    internal static readonly Color SuccessLight = Color.FromArgb(236, 253, 245);
    internal static readonly Color NeutralLight = Color.FromArgb(244, 246, 247);

    internal static readonly Font BodyFont = new("Segoe UI", 9.5F);
    internal static readonly Font SmallFont = new("Segoe UI", 8.5F);
    internal static readonly Font LabelFont = new("Segoe UI", 9.5F, FontStyle.Bold);
    internal static readonly Font BrandFont = new("Segoe UI", 12F, FontStyle.Bold);
    internal static readonly Font PageTitleFont = new("Segoe UI", 19F, FontStyle.Bold);
    internal static readonly Font SectionFont = new("Segoe UI", 12F, FontStyle.Bold);
    internal static readonly Font MetricFont = new("Segoe UI", 17F, FontStyle.Bold);
}

internal static class UiControls
{
    internal static Button Button(string text, ButtonKind kind)
    {
        var button = new Button
        {
            Text = text,
            Font = UiPalette.BodyFont,
            Height = 40,
            Width = Math.Max(112, TextRenderer.MeasureText(text, UiPalette.BodyFont).Width + 28),
            Padding = new Padding(12, 0, 12, 0),
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0, 0, 8, 0)
        };
        button.FlatAppearance.BorderSize = kind == ButtonKind.Outline ? 1 : 0;

        switch (kind)
        {
            case ButtonKind.Primary:
                button.BackColor = UiPalette.AccentDark;
                button.ForeColor = Color.White;
                button.FlatAppearance.MouseOverBackColor = UiPalette.Accent;
                break;
            case ButtonKind.Outline:
                button.BackColor = UiPalette.Surface;
                button.ForeColor = UiPalette.Text;
                button.FlatAppearance.BorderColor = UiPalette.Border;
                button.FlatAppearance.MouseOverBackColor = UiPalette.NeutralLight;
                break;
            case ButtonKind.Secondary:
                button.BackColor = UiPalette.NeutralLight;
                button.ForeColor = UiPalette.Text;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 237, 237);
                break;
            default:
                button.BackColor = UiPalette.Surface;
                button.ForeColor = UiPalette.Muted;
                button.FlatAppearance.MouseOverBackColor = UiPalette.NeutralLight;
                break;
        }

        return button;
    }

    internal static Panel SurfacePanel()
    {
        return new Panel
        {
            BackColor = UiPalette.Surface,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 0, 0, 14)
        };
    }

    internal static Label Label(
        string text,
        Font? font = null,
        Color? color = null,
        bool autoSize = true)
    {
        return new Label
        {
            Text = text,
            Font = font ?? UiPalette.BodyFont,
            ForeColor = color ?? UiPalette.Text,
            AutoSize = autoSize
        };
    }

    internal static TextBox TextBox(string placeholder)
    {
        return new TextBox
        {
            PlaceholderText = placeholder,
            Multiline = true,
            Font = UiPalette.BodyFont,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = UiPalette.Surface,
            ForeColor = UiPalette.Text,
            Height = 40,
            Margin = new Padding(0, 4, 0, 12)
        };
    }

    internal static DataGridView Grid()
    {
        return new DataGridView
        {
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = UiPalette.Surface,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
            ColumnHeadersHeight = 42,
            EnableHeadersVisualStyles = false,
            Font = UiPalette.BodyFont,
            GridColor = UiPalette.Border,
            MultiSelect = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            RowTemplate = { Height = 40 },
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            DefaultCellStyle =
            {
                BackColor = UiPalette.Surface,
                ForeColor = UiPalette.Text,
                SelectionBackColor = UiPalette.AccentLight,
                SelectionForeColor = UiPalette.Text,
                Padding = new Padding(8, 0, 8, 0)
            },
            ColumnHeadersDefaultCellStyle =
            {
                BackColor = UiPalette.NeutralLight,
                ForeColor = UiPalette.Muted,
                Font = UiPalette.SmallFont,
                Padding = new Padding(8, 0, 8, 0)
            }
        };
    }

    internal static Panel PageRoot()
    {
        return new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = UiPalette.Page,
            Padding = new Padding(22)
        };
    }

    internal static TableLayoutPanel PageBody(Control root)
    {
        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 0,
            BackColor = UiPalette.Page,
            Padding = Padding.Empty,
            Margin = Padding.Empty
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.Controls.Add(body);
        root.Resize += (_, _) => body.Width = Math.Max(100, root.ClientSize.Width - 44);
        body.Width = Math.Max(100, root.ClientSize.Width - 44);
        return body;
    }

    internal static Control PageHeading(
        string title,
        string subtitle,
        string? actionText = null,
        EventHandler? action = null)
    {
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 18),
            BackColor = UiPalette.Page
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var textPanel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            Margin = Padding.Empty,
            BackColor = UiPalette.Page
        };
        textPanel.Controls.Add(Label(title, UiPalette.PageTitleFont));
        textPanel.Controls.Add(Label(subtitle, UiPalette.BodyFont, UiPalette.Muted));
        header.Controls.Add(textPanel, 0, 0);

        if (actionText != null)
        {
            var button = Button(actionText, ButtonKind.Primary);
            button.Anchor = AnchorStyles.Right;
            button.Margin = new Padding(12, 0, 0, 0);
            if (action != null)
            {
                button.Click += action;
            }
            header.Controls.Add(button, 1, 0);
        }

        return header;
    }

    internal static Control MetricStrip(params (string Label, string Value)[] metrics)
    {
        var strip = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 82,
            ColumnCount = metrics.Length,
            RowCount = 1,
            BackColor = UiPalette.Surface,
            CellBorderStyle = TableLayoutPanelCellBorderStyle.Single,
            Margin = new Padding(0, 0, 0, 20),
            Padding = new Padding(8, 4, 8, 4),
            BorderStyle = BorderStyle.FixedSingle
        };
        foreach (var _ in metrics)
        {
            strip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / metrics.Length));
        }

        for (var index = 0; index < metrics.Length; index++)
        {
            var cell = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(12, 8, 8, 4),
                Margin = Padding.Empty,
                BackColor = UiPalette.Surface
            };
            cell.Controls.Add(Label(metrics[index].Label, UiPalette.SmallFont, UiPalette.Muted));
            cell.Controls.Add(Label(metrics[index].Value, UiPalette.MetricFont));
            strip.Controls.Add(cell, index, 0);
        }

        return strip;
    }

    internal static Control SectionHeading(string title, string detail)
    {
        var row = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 42,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 8),
            BackColor = UiPalette.Page
        };
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        row.Controls.Add(Label(title, UiPalette.SectionFont), 0, 0);
        var description = Label(detail, UiPalette.SmallFont, UiPalette.Muted);
        description.Anchor = AnchorStyles.Right;
        row.Controls.Add(description, 1, 0);
        return row;
    }

    internal static Control StatusBadge(string text, bool occupied)
    {
        return new Label
        {
            Text = text,
            Font = UiPalette.SmallFont,
            ForeColor = occupied ? UiPalette.AccentDark : UiPalette.Success,
            BackColor = occupied ? UiPalette.AccentLight : UiPalette.SuccessLight,
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = true,
            Padding = new Padding(8, 4, 8, 4),
            Margin = Padding.Empty
        };
    }

    internal static TableLayoutPanel DialogBody(Form form)
    {
        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            ColumnCount = 1,
            RowCount = 0,
            Padding = new Padding(24),
            BackColor = UiPalette.Surface,
            GrowStyle = TableLayoutPanelGrowStyle.AddRows
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.ControlAdded += (_, e) =>
        {
            if (e.Control is not { } control)
            {
                return;
            }

            body.RowCount++;
            body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            body.SetRow(control, body.RowCount - 1);
        };
        form.Controls.Add(body);
        return body;
    }

    internal static void AddField(Control parent, string label, Control input)
    {
        var field = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0, 8, 0, 4),
            BackColor = UiPalette.Surface
        };
        field.Controls.Add(Label(label, UiPalette.LabelFont), 0, 0);
        input.Dock = DockStyle.Top;
        input.Margin = new Padding(0, 6, 0, 2);
        field.Controls.Add(input, 0, 1);
        parent.Controls.Add(field);
    }

    internal static void AddDialogFooter(Control parent, string primaryText, Action primaryAction)
    {
        var footer = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Margin = new Padding(0, 16, 0, 0),
            BackColor = UiPalette.Surface
        };
        var primary = Button(primaryText, ButtonKind.Primary);
        primary.Click += (_, _) => primaryAction();
        footer.Controls.Add(primary);
        var cancel = Button("Đóng", ButtonKind.Outline);
        cancel.Click += (_, _) => parent.FindForm()?.Close();
        footer.Controls.Add(cancel);
        parent.Controls.Add(footer);
    }

    internal static void ConfigureDialog(Form form, string title, Size size)
    {
        form.Text = title;
        form.Size = size;
        form.MinimumSize = size;
        form.MaximumSize = size;
        form.StartPosition = FormStartPosition.CenterParent;
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.MaximizeBox = false;
        form.MinimizeBox = false;
        form.BackColor = UiPalette.Page;
        form.Font = UiPalette.BodyFont;
    }

    internal static void ShowNotConnected(IWin32Window owner, string feature)
    {
        MessageBox.Show(
            owner,
            $"{feature} chưa được kết nối; dữ liệu mẫu không được lưu.",
            "Chưa kết nối",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
