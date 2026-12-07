#nullable disable

namespace BadmintonCourtManager;

partial class CourtManagementForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Panel pageRoot;
    private System.Windows.Forms.TableLayoutPanel pageBody;
    private System.Windows.Forms.Panel headingPanel;
    private System.Windows.Forms.Label titleLabel;
    private System.Windows.Forms.Label subtitleLabel;
    private System.Windows.Forms.Button checkInButton;
    private System.Windows.Forms.TableLayoutPanel metricsPanel;
    private System.Windows.Forms.Label metricLabel1;
    private System.Windows.Forms.Label metricValue1;
    private System.Windows.Forms.Label metricLabel2;
    private System.Windows.Forms.Label metricValue2;
    private System.Windows.Forms.Label metricLabel3;
    private System.Windows.Forms.Label metricValue3;
    private System.Windows.Forms.Label metricLabel4;
    private System.Windows.Forms.Label metricValue4;
    private System.Windows.Forms.TableLayoutPanel sectionPanel;
    private System.Windows.Forms.Label sectionTitleLabel;
    private System.Windows.Forms.Label sectionDetailLabel;
    private System.Windows.Forms.TableLayoutPanel courtGrid;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pageRoot = new Panel();
        pageBody = new TableLayoutPanel();
        headingPanel = new Panel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        checkInButton = new Button();
        metricsPanel = new TableLayoutPanel();
        metricLabel1 = new Label();
        metricValue1 = new Label();
        metricLabel2 = new Label();
        metricValue2 = new Label();
        metricLabel3 = new Label();
        metricValue3 = new Label();
        metricLabel4 = new Label();
        metricValue4 = new Label();
        sectionPanel = new TableLayoutPanel();
        sectionTitleLabel = new Label();
        sectionDetailLabel = new Label();
        courtGrid = new TableLayoutPanel();
        pageRoot.SuspendLayout();
        pageBody.SuspendLayout();
        headingPanel.SuspendLayout();
        metricsPanel.SuspendLayout();
        sectionPanel.SuspendLayout();
        SuspendLayout();
        // 
        // pageRoot
        // 
        pageRoot.AutoScroll = true;
        pageRoot.BackColor = Color.FromArgb(245, 247, 247);
        pageRoot.Controls.Add(pageBody);
        pageRoot.Dock = DockStyle.Fill;
        pageRoot.Location = new Point(0, 0);
        pageRoot.Name = "pageRoot";
        pageRoot.Padding = new Padding(22);
        pageRoot.Size = new Size(1080, 720);
        pageRoot.TabIndex = 0;
        // 
        // pageBody
        // 
        pageBody.AutoSize = true;
        pageBody.BackColor = Color.FromArgb(245, 247, 247);
        pageBody.ColumnCount = 1;
        pageBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pageBody.Controls.Add(headingPanel, 0, 0);
        pageBody.Controls.Add(metricsPanel, 0, 1);
        pageBody.Controls.Add(sectionPanel, 0, 2);
        pageBody.Controls.Add(courtGrid, 0, 3);
        pageBody.Dock = DockStyle.Top;
        pageBody.Location = new Point(22, 22);
        pageBody.Margin = new Padding(0);
        pageBody.Name = "pageBody";
        pageBody.RowCount = 4;
        pageBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        pageBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 102F));
        pageBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        pageBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 632F));
        pageBody.Size = new Size(1015, 860);
        pageBody.TabIndex = 0;
        // 
        // headingPanel
        // 
        headingPanel.BackColor = Color.FromArgb(245, 247, 247);
        headingPanel.Controls.Add(titleLabel);
        headingPanel.Controls.Add(subtitleLabel);
        headingPanel.Controls.Add(checkInButton);
        headingPanel.Dock = DockStyle.Fill;
        headingPanel.Location = new Point(0, 0);
        headingPanel.Margin = new Padding(0, 0, 0, 12);
        headingPanel.Name = "headingPanel";
        headingPanel.Size = new Size(1015, 58);
        headingPanel.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(35, 43, 45);
        titleLabel.Location = new Point(0, 0);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(193, 45);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Quản lý sân";
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoSize = true;
        subtitleLabel.Font = new Font("Segoe UI", 9.5F);
        subtitleLabel.ForeColor = Color.FromArgb(102, 113, 116);
        subtitleLabel.Location = new Point(2, 42);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(320, 21);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "Theo dõi tình trạng và phiên chơi của 12 sân.";
        // 
        // checkInButton
        // 
        checkInButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        checkInButton.BackColor = Color.FromArgb(15, 118, 110);
        checkInButton.FlatAppearance.BorderSize = 0;
        checkInButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(13, 148, 136);
        checkInButton.FlatStyle = FlatStyle.Flat;
        checkInButton.Font = new Font("Segoe UI", 9.5F);
        checkInButton.ForeColor = Color.White;
        checkInButton.Location = new Point(862, 8);
        checkInButton.Name = "checkInButton";
        checkInButton.Size = new Size(135, 40);
        checkInButton.TabIndex = 2;
        checkInButton.Text = "+ Nhận sân";
        checkInButton.UseVisualStyleBackColor = false;
        // 
        // metricsPanel
        // 
        metricsPanel.BackColor = Color.White;
        metricsPanel.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
        metricsPanel.ColumnCount = 4;
        metricsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        metricsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        metricsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        metricsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        metricsPanel.Controls.Add(metricLabel1, 0, 0);
        metricsPanel.Controls.Add(metricValue1, 0, 1);
        metricsPanel.Controls.Add(metricLabel2, 1, 0);
        metricsPanel.Controls.Add(metricValue2, 1, 1);
        metricsPanel.Controls.Add(metricLabel3, 2, 0);
        metricsPanel.Controls.Add(metricValue3, 2, 1);
        metricsPanel.Controls.Add(metricLabel4, 3, 0);
        metricsPanel.Controls.Add(metricValue4, 3, 1);
        metricsPanel.Dock = DockStyle.Fill;
        metricsPanel.Location = new Point(0, 76);
        metricsPanel.Margin = new Padding(0, 0, 0, 20);
        metricsPanel.Name = "metricsPanel";
        metricsPanel.Padding = new Padding(12, 8, 8, 4);
        metricsPanel.RowCount = 2;
        metricsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        metricsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        metricsPanel.Size = new Size(1015, 82);
        metricsPanel.TabIndex = 1;
        // 
        // metricLabel1
        // 
        metricLabel1.AutoSize = true;
        metricLabel1.Font = new Font("Segoe UI", 8.5F);
        metricLabel1.ForeColor = Color.FromArgb(102, 113, 116);
        metricLabel1.Location = new Point(16, 9);
        metricLabel1.Name = "metricLabel1";
        metricLabel1.Size = new Size(88, 20);
        metricLabel1.TabIndex = 0;
        metricLabel1.Text = "Tổng số sân";
        // 
        // metricValue1
        // 
        metricValue1.AutoSize = true;
        metricValue1.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        metricValue1.ForeColor = Color.FromArgb(35, 43, 45);
        metricValue1.Location = new Point(16, 40);
        metricValue1.Name = "metricValue1";
        metricValue1.Size = new Size(51, 37);
        metricValue1.TabIndex = 1;
        metricValue1.Text = "12";
        // 
        // metricLabel2
        // 
        metricLabel2.AutoSize = true;
        metricLabel2.Font = new Font("Segoe UI", 8.5F);
        metricLabel2.ForeColor = Color.FromArgb(102, 113, 116);
        metricLabel2.Location = new Point(264, 9);
        metricLabel2.Name = "metricLabel2";
        metricLabel2.Size = new Size(73, 20);
        metricLabel2.TabIndex = 2;
        metricLabel2.Text = "Sân trống";
        // 
        // metricValue2
        // 
        metricValue2.AutoSize = true;
        metricValue2.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        metricValue2.ForeColor = Color.FromArgb(35, 43, 45);
        metricValue2.Location = new Point(264, 40);
        metricValue2.Name = "metricValue2";
        metricValue2.Size = new Size(34, 37);
        metricValue2.TabIndex = 3;
        metricValue2.Text = "7";
        // 
        // metricLabel3
        // 
        metricLabel3.AutoSize = true;
        metricLabel3.Font = new Font("Segoe UI", 8.5F);
        metricLabel3.ForeColor = Color.FromArgb(102, 113, 116);
        metricLabel3.Location = new Point(512, 9);
        metricLabel3.Name = "metricLabel3";
        metricLabel3.Size = new Size(102, 20);
        metricLabel3.TabIndex = 4;
        metricLabel3.Text = "Đang sử dụng";
        // 
        // metricValue3
        // 
        metricValue3.AutoSize = true;
        metricValue3.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        metricValue3.ForeColor = Color.FromArgb(35, 43, 45);
        metricValue3.Location = new Point(512, 40);
        metricValue3.Name = "metricValue3";
        metricValue3.Size = new Size(34, 37);
        metricValue3.TabIndex = 5;
        metricValue3.Text = "5";
        // 
        // metricLabel4
        // 
        metricLabel4.AutoSize = true;
        metricLabel4.Font = new Font("Segoe UI", 8.5F);
        metricLabel4.ForeColor = Color.FromArgb(102, 113, 116);
        metricLabel4.Location = new Point(760, 9);
        metricLabel4.Name = "metricLabel4";
        metricLabel4.Size = new Size(139, 20);
        metricLabel4.TabIndex = 6;
        metricLabel4.Text = "Doanh thu hôm nay";
        // 
        // metricValue4
        // 
        metricValue4.AutoSize = true;
        metricValue4.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        metricValue4.ForeColor = Color.FromArgb(35, 43, 45);
        metricValue4.Location = new Point(760, 40);
        metricValue4.Name = "metricValue4";
        metricValue4.Size = new Size(179, 37);
        metricValue4.TabIndex = 7;
        metricValue4.Text = "1.482.000 ₫";
        // 
        // sectionPanel
        // 
        sectionPanel.BackColor = Color.FromArgb(245, 247, 247);
        sectionPanel.ColumnCount = 2;
        sectionPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sectionPanel.ColumnStyles.Add(new ColumnStyle());
        sectionPanel.Controls.Add(sectionTitleLabel, 0, 0);
        sectionPanel.Controls.Add(sectionDetailLabel, 1, 0);
        sectionPanel.Dock = DockStyle.Fill;
        sectionPanel.Location = new Point(0, 178);
        sectionPanel.Margin = new Padding(0, 0, 0, 8);
        sectionPanel.Name = "sectionPanel";
        sectionPanel.RowCount = 1;
        sectionPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        sectionPanel.Size = new Size(1015, 42);
        sectionPanel.TabIndex = 2;
        // 
        // sectionTitleLabel
        // 
        sectionTitleLabel.AutoSize = true;
        sectionTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        sectionTitleLabel.ForeColor = Color.FromArgb(35, 43, 45);
        sectionTitleLabel.Location = new Point(3, 0);
        sectionTitleLabel.Name = "sectionTitleLabel";
        sectionTitleLabel.Size = new Size(105, 28);
        sectionTitleLabel.TabIndex = 0;
        sectionTitleLabel.Text = "Sơ đồ sân";
        // 
        // sectionDetailLabel
        // 
        sectionDetailLabel.Anchor = AnchorStyles.Right;
        sectionDetailLabel.AutoSize = true;
        sectionDetailLabel.Font = new Font("Segoe UI", 8.5F);
        sectionDetailLabel.ForeColor = Color.FromArgb(102, 113, 116);
        sectionDetailLabel.Location = new Point(847, 11);
        sectionDetailLabel.Name = "sectionDetailLabel";
        sectionDetailLabel.Size = new Size(165, 20);
        sectionDetailLabel.TabIndex = 1;
        sectionDetailLabel.Text = "12 sân · 5 đang sử dụng";
        // 
        // courtGrid
        // 
        courtGrid.BackColor = Color.FromArgb(245, 247, 247);
        courtGrid.ColumnCount = 3;
        courtGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        courtGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        courtGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334F));
        courtGrid.Dock = DockStyle.Fill;
        courtGrid.Location = new Point(0, 228);
        courtGrid.Margin = new Padding(0, 0, 0, 0);
        courtGrid.Name = "courtGrid";
        courtGrid.RowCount = 4;
        courtGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 158F));
        courtGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 158F));
        courtGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 158F));
        courtGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 158F));
        courtGrid.Size = new Size(1015, 632);
        courtGrid.TabIndex = 3;
        // 
        // CourtManagementForm
        // 
        AutoScaleDimensions = new SizeF(9F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 247);
        ClientSize = new Size(1080, 720);
        Controls.Add(pageRoot);
        Font = new Font("Segoe UI", 9.5F);
        Name = "CourtManagementForm";
        Text = "Quản lý sân";
        pageRoot.ResumeLayout(false);
        pageRoot.PerformLayout();
        pageBody.ResumeLayout(false);
        headingPanel.ResumeLayout(false);
        headingPanel.PerformLayout();
        metricsPanel.ResumeLayout(false);
        metricsPanel.PerformLayout();
        sectionPanel.ResumeLayout(false);
        sectionPanel.PerformLayout();
        ResumeLayout(false);
    }

}
