#nullable disable

namespace BadmintonCourtManager;

partial class RevenueForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Panel pageRoot;
    private System.Windows.Forms.TableLayoutPanel pageBody;
    private System.Windows.Forms.Panel headingPanel;
    private System.Windows.Forms.Label titleLabel;
    private System.Windows.Forms.Label subtitleLabel;
    private System.Windows.Forms.FlowLayoutPanel datePanel;
    private System.Windows.Forms.Label dateLabel;
    private System.Windows.Forms.DateTimePicker revenueDatePicker;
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
    private System.Windows.Forms.DataGridView revenueGrid;
    private System.Windows.Forms.DataGridViewTextBoxColumn codeColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn customerColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn courtColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn timeColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn amountColumn;
    private System.Windows.Forms.Label noteLabel;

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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        pageRoot = new Panel();
        pageBody = new TableLayoutPanel();
        headingPanel = new Panel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        datePanel = new FlowLayoutPanel();
        dateLabel = new Label();
        revenueDatePicker = new DateTimePicker();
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
        revenueGrid = new DataGridView();
        codeColumn = new DataGridViewTextBoxColumn();
        customerColumn = new DataGridViewTextBoxColumn();
        courtColumn = new DataGridViewTextBoxColumn();
        timeColumn = new DataGridViewTextBoxColumn();
        amountColumn = new DataGridViewTextBoxColumn();
        noteLabel = new Label();
        pageRoot.SuspendLayout();
        pageBody.SuspendLayout();
        headingPanel.SuspendLayout();
        datePanel.SuspendLayout();
        metricsPanel.SuspendLayout();
        sectionPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)revenueGrid).BeginInit();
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
        pageBody.Controls.Add(datePanel, 0, 1);
        pageBody.Controls.Add(metricsPanel, 0, 2);
        pageBody.Controls.Add(sectionPanel, 0, 3);
        pageBody.Controls.Add(revenueGrid, 0, 4);
        pageBody.Controls.Add(noteLabel, 0, 5);
        pageBody.Dock = DockStyle.Top;
        pageBody.Location = new Point(22, 22);
        pageBody.Margin = new Padding(0);
        pageBody.Name = "pageBody";
        pageBody.RowCount = 6;
        pageBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        pageBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        pageBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 102F));
        pageBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        pageBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 340F));
        pageBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        pageBody.Size = new Size(1036, 654);
        pageBody.TabIndex = 0;
        // 
        // headingPanel
        // 
        headingPanel.BackColor = Color.FromArgb(245, 247, 247);
        headingPanel.Controls.Add(titleLabel);
        headingPanel.Controls.Add(subtitleLabel);
        headingPanel.Dock = DockStyle.Fill;
        headingPanel.Location = new Point(0, 0);
        headingPanel.Margin = new Padding(0, 0, 0, 18);
        headingPanel.Name = "headingPanel";
        headingPanel.Size = new Size(1036, 58);
        headingPanel.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(35, 43, 45);
        titleLabel.Location = new Point(0, 0);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(178, 45);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Doanh thu";
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoSize = true;
        subtitleLabel.Font = new Font("Segoe UI", 9.5F);
        subtitleLabel.ForeColor = Color.FromArgb(102, 113, 116);
        subtitleLabel.Location = new Point(2, 42);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(225, 21);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "Thống kê doanh thu theo ngày.";
        // 
        // datePanel
        // 
        datePanel.Controls.Add(dateLabel);
        datePanel.Controls.Add(revenueDatePicker);
        datePanel.Dock = DockStyle.Fill;
        datePanel.Location = new Point(0, 76);
        datePanel.Margin = new Padding(0, 0, 0, 12);
        datePanel.Name = "datePanel";
        datePanel.Size = new Size(1036, 38);
        datePanel.TabIndex = 1;
        datePanel.WrapContents = false;
        // 
        // dateLabel
        // 
        dateLabel.AutoSize = true;
        dateLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dateLabel.ForeColor = Color.FromArgb(35, 43, 45);
        dateLabel.Location = new Point(0, 8);
        dateLabel.Margin = new Padding(0, 8, 12, 0);
        dateLabel.Name = "dateLabel";
        dateLabel.Size = new Size(123, 21);
        dateLabel.TabIndex = 0;
        dateLabel.Text = "Ngày thống kê";
        // 
        // revenueDatePicker
        // 
        revenueDatePicker.CustomFormat = "dd/MM/yyyy";
        revenueDatePicker.Font = new Font("Segoe UI", 9.5F);
        revenueDatePicker.Format = DateTimePickerFormat.Custom;
        revenueDatePicker.Location = new Point(135, 0);
        revenueDatePicker.Margin = new Padding(0);
        revenueDatePicker.Name = "revenueDatePicker";
        revenueDatePicker.Size = new Size(220, 29);
        revenueDatePicker.TabIndex = 1;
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
        metricsPanel.Location = new Point(0, 126);
        metricsPanel.Margin = new Padding(0, 0, 0, 20);
        metricsPanel.Name = "metricsPanel";
        metricsPanel.Padding = new Padding(12, 8, 8, 4);
        metricsPanel.RowCount = 2;
        metricsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        metricsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        metricsPanel.Size = new Size(1036, 82);
        metricsPanel.TabIndex = 2;
        // 
        // metricLabel1
        // 
        metricLabel1.AutoSize = true;
        metricLabel1.Font = new Font("Segoe UI", 8.5F);
        metricLabel1.ForeColor = Color.FromArgb(102, 113, 116);
        metricLabel1.Location = new Point(16, 9);
        metricLabel1.Name = "metricLabel1";
        metricLabel1.Size = new Size(114, 20);
        metricLabel1.TabIndex = 0;
        metricLabel1.Text = "Tổng doanh thu";
        // 
        // metricValue1
        // 
        metricValue1.AutoSize = true;
        metricValue1.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        metricValue1.ForeColor = Color.FromArgb(35, 43, 45);
        metricValue1.Location = new Point(16, 40);
        metricValue1.Name = "metricValue1";
        metricValue1.Size = new Size(179, 37);
        metricValue1.TabIndex = 1;
        metricValue1.Text = "1.482.000 ₫";
        metricValue1.Click += metricValue1_Click;
        // 
        // metricLabel2
        // 
        metricLabel2.AutoSize = true;
        metricLabel2.Font = new Font("Segoe UI", 8.5F);
        metricLabel2.ForeColor = Color.FromArgb(102, 113, 116);
        metricLabel2.Location = new Point(269, 9);
        metricLabel2.Name = "metricLabel2";
        metricLabel2.Size = new Size(63, 20);
        metricLabel2.TabIndex = 2;
        metricLabel2.Text = "Tiền sân";
        // 
        // metricValue2
        // 
        metricValue2.AutoSize = true;
        metricValue2.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        metricValue2.ForeColor = Color.FromArgb(35, 43, 45);
        metricValue2.Location = new Point(269, 40);
        metricValue2.Name = "metricValue2";
        metricValue2.Size = new Size(179, 37);
        metricValue2.TabIndex = 3;
        metricValue2.Text = "1.188.000 ₫";
        // 
        // metricLabel3
        // 
        metricLabel3.AutoSize = true;
        metricLabel3.Font = new Font("Segoe UI", 8.5F);
        metricLabel3.ForeColor = Color.FromArgb(102, 113, 116);
        metricLabel3.Location = new Point(522, 9);
        metricLabel3.Name = "metricLabel3";
        metricLabel3.Size = new Size(58, 20);
        metricLabel3.TabIndex = 4;
        metricLabel3.Text = "Dịch vụ";
        // 
        // metricValue3
        // 
        metricValue3.AutoSize = true;
        metricValue3.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        metricValue3.ForeColor = Color.FromArgb(35, 43, 45);
        metricValue3.Location = new Point(522, 40);
        metricValue3.Name = "metricValue3";
        metricValue3.Size = new Size(154, 37);
        metricValue3.TabIndex = 5;
        metricValue3.Text = "294.000 ₫";
        // 
        // metricLabel4
        // 
        metricLabel4.AutoSize = true;
        metricLabel4.Font = new Font("Segoe UI", 8.5F);
        metricLabel4.ForeColor = Color.FromArgb(102, 113, 116);
        metricLabel4.Location = new Point(775, 9);
        metricLabel4.Name = "metricLabel4";
        metricLabel4.Size = new Size(85, 20);
        metricLabel4.TabIndex = 6;
        metricLabel4.Text = "Số hóa đơn";
        // 
        // metricValue4
        // 
        metricValue4.AutoSize = true;
        metricValue4.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        metricValue4.ForeColor = Color.FromArgb(35, 43, 45);
        metricValue4.Location = new Point(775, 40);
        metricValue4.Name = "metricValue4";
        metricValue4.Size = new Size(34, 37);
        metricValue4.TabIndex = 7;
        metricValue4.Text = "5";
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
        sectionPanel.Location = new Point(0, 228);
        sectionPanel.Margin = new Padding(0, 0, 0, 8);
        sectionPanel.Name = "sectionPanel";
        sectionPanel.RowCount = 1;
        sectionPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        sectionPanel.Size = new Size(1036, 42);
        sectionPanel.TabIndex = 3;
        // 
        // sectionTitleLabel
        // 
        sectionTitleLabel.AutoSize = true;
        sectionTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        sectionTitleLabel.ForeColor = Color.FromArgb(35, 43, 45);
        sectionTitleLabel.Location = new Point(3, 0);
        sectionTitleLabel.Name = "sectionTitleLabel";
        sectionTitleLabel.Size = new Size(204, 28);
        sectionTitleLabel.TabIndex = 0;
        sectionTitleLabel.Text = "Hóa đơn trong ngày";
        // 
        // sectionDetailLabel
        // 
        sectionDetailLabel.Anchor = AnchorStyles.Right;
        sectionDetailLabel.AutoSize = true;
        sectionDetailLabel.Font = new Font("Segoe UI", 8.5F);
        sectionDetailLabel.ForeColor = Color.FromArgb(102, 113, 116);
        sectionDetailLabel.Location = new Point(924, 11);
        sectionDetailLabel.Name = "sectionDetailLabel";
        sectionDetailLabel.Size = new Size(109, 20);
        sectionDetailLabel.TabIndex = 1;
        sectionDetailLabel.Text = "5 hóa đơn mẫu";
        // 
        // revenueGrid
        // 
        revenueGrid.AllowUserToAddRows = false;
        revenueGrid.AllowUserToDeleteRows = false;
        revenueGrid.AllowUserToResizeRows = false;
        revenueGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        revenueGrid.BackgroundColor = Color.White;
        revenueGrid.BorderStyle = BorderStyle.None;
        revenueGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        revenueGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(244, 246, 247);
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.5F);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(102, 113, 116);
        dataGridViewCellStyle1.Padding = new Padding(8, 0, 8, 0);
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        revenueGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        revenueGrid.ColumnHeadersHeight = 42;
        revenueGrid.Columns.AddRange(new DataGridViewColumn[] { codeColumn, customerColumn, courtColumn, timeColumn, amountColumn });
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.White;
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(35, 43, 45);
        dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(230, 250, 247);
        dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(35, 43, 45);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        revenueGrid.DefaultCellStyle = dataGridViewCellStyle2;
        revenueGrid.Dock = DockStyle.Fill;
        revenueGrid.EnableHeadersVisualStyles = false;
        revenueGrid.Font = new Font("Segoe UI", 9.5F);
        revenueGrid.GridColor = Color.FromArgb(224, 230, 230);
        revenueGrid.Location = new Point(3, 281);
        revenueGrid.MultiSelect = false;
        revenueGrid.Name = "revenueGrid";
        revenueGrid.ReadOnly = true;
        revenueGrid.RowHeadersVisible = false;
        revenueGrid.RowHeadersWidth = 51;
        revenueGrid.RowTemplate.Height = 40;
        revenueGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        revenueGrid.Size = new Size(1030, 334);
        revenueGrid.TabIndex = 4;
        // 
        // codeColumn
        // 
        codeColumn.HeaderText = "Mã hóa đơn";
        codeColumn.MinimumWidth = 6;
        codeColumn.Name = "codeColumn";
        codeColumn.ReadOnly = true;
        // 
        // customerColumn
        // 
        customerColumn.HeaderText = "Khách hàng";
        customerColumn.MinimumWidth = 6;
        customerColumn.Name = "customerColumn";
        customerColumn.ReadOnly = true;
        // 
        // courtColumn
        // 
        courtColumn.HeaderText = "Sân";
        courtColumn.MinimumWidth = 6;
        courtColumn.Name = "courtColumn";
        courtColumn.ReadOnly = true;
        // 
        // timeColumn
        // 
        timeColumn.HeaderText = "Thời gian";
        timeColumn.MinimumWidth = 6;
        timeColumn.Name = "timeColumn";
        timeColumn.ReadOnly = true;
        // 
        // amountColumn
        // 
        amountColumn.HeaderText = "Doanh thu";
        amountColumn.MinimumWidth = 6;
        amountColumn.Name = "amountColumn";
        amountColumn.ReadOnly = true;
        // 
        // noteLabel
        // 
        noteLabel.AutoSize = true;
        noteLabel.Font = new Font("Segoe UI", 8.5F);
        noteLabel.ForeColor = Color.FromArgb(102, 113, 116);
        noteLabel.Location = new Point(0, 628);
        noteLabel.Margin = new Padding(0, 10, 0, 0);
        noteLabel.Name = "noteLabel";
        noteLabel.Size = new Size(343, 20);
        noteLabel.TabIndex = 5;
        noteLabel.Text = "Số liệu minh họa; bộ lọc ngày chưa kết nối dữ liệu.";
        // 
        // RevenueForm
        // 
        AutoScaleDimensions = new SizeF(9F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 247);
        ClientSize = new Size(1080, 720);
        Controls.Add(pageRoot);
        Font = new Font("Segoe UI", 9.5F);
        Name = "RevenueForm";
        Text = "Doanh thu";
        pageRoot.ResumeLayout(false);
        pageRoot.PerformLayout();
        pageBody.ResumeLayout(false);
        pageBody.PerformLayout();
        headingPanel.ResumeLayout(false);
        headingPanel.PerformLayout();
        datePanel.ResumeLayout(false);
        datePanel.PerformLayout();
        metricsPanel.ResumeLayout(false);
        metricsPanel.PerformLayout();
        sectionPanel.ResumeLayout(false);
        sectionPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)revenueGrid).EndInit();
        ResumeLayout(false);
    }
}
