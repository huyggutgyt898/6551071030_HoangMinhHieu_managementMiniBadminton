#nullable disable

namespace BadmintonCourtManager;

partial class InvoiceForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Panel pageRoot;
    private System.Windows.Forms.TableLayoutPanel pageBody;
    private System.Windows.Forms.Panel headingPanel;
    private System.Windows.Forms.Label titleLabel;
    private System.Windows.Forms.Label subtitleLabel;
    private System.Windows.Forms.FlowLayoutPanel filterPanel;
    private System.Windows.Forms.DateTimePicker invoiceDatePicker;
    private System.Windows.Forms.Button exportButton;
    private System.Windows.Forms.DataGridView invoiceGrid;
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
        components = new System.ComponentModel.Container();
        pageRoot = new System.Windows.Forms.Panel();
        pageBody = new System.Windows.Forms.TableLayoutPanel();
        headingPanel = new System.Windows.Forms.Panel();
        titleLabel = new System.Windows.Forms.Label();
        subtitleLabel = new System.Windows.Forms.Label();
        filterPanel = new System.Windows.Forms.FlowLayoutPanel();
        invoiceDatePicker = new System.Windows.Forms.DateTimePicker();
        exportButton = new System.Windows.Forms.Button();
        invoiceGrid = new System.Windows.Forms.DataGridView();
        codeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        customerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        courtColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        timeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        amountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        noteLabel = new System.Windows.Forms.Label();
        pageRoot.SuspendLayout();
        pageBody.SuspendLayout();
        headingPanel.SuspendLayout();
        filterPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)invoiceGrid).BeginInit();
        SuspendLayout();
        pageRoot.AutoScroll = true;
        pageRoot.BackColor = System.Drawing.Color.FromArgb(245, 247, 247);
        pageRoot.Controls.Add(pageBody);
        pageRoot.Dock = System.Windows.Forms.DockStyle.Fill;
        pageRoot.Padding = new System.Windows.Forms.Padding(22);
        pageRoot.Name = "pageRoot";
        pageRoot.TabIndex = 0;
        pageBody.AutoSize = true;
        pageBody.BackColor = System.Drawing.Color.FromArgb(245, 247, 247);
        pageBody.ColumnCount = 1;
        pageBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        pageBody.Controls.Add(headingPanel, 0, 0);
        pageBody.Controls.Add(filterPanel, 0, 1);
        pageBody.Controls.Add(invoiceGrid, 0, 2);
        pageBody.Controls.Add(noteLabel, 0, 3);
        pageBody.Dock = System.Windows.Forms.DockStyle.Top;
        pageBody.Location = new System.Drawing.Point(22, 22);
        pageBody.Margin = System.Windows.Forms.Padding.Empty;
        pageBody.Name = "pageBody";
        pageBody.RowCount = 4;
        pageBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
        pageBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
        pageBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 380F));
        pageBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        pageBody.Size = new System.Drawing.Size(1000, 548);
        pageBody.TabIndex = 0;
        headingPanel.BackColor = System.Drawing.Color.FromArgb(245, 247, 247);
        headingPanel.Controls.Add(titleLabel);
        headingPanel.Controls.Add(subtitleLabel);
        headingPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        headingPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 18);
        headingPanel.Name = "headingPanel";
        headingPanel.TabIndex = 0;
        titleLabel.AutoSize = true;
        titleLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
        titleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        titleLabel.Location = new System.Drawing.Point(0, 0);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new System.Drawing.Size(104, 36);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Hóa đơn";
        subtitleLabel.AutoSize = true;
        subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        subtitleLabel.Location = new System.Drawing.Point(2, 42);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new System.Drawing.Size(389, 17);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "Các hóa đơn mẫu trong ngày; bấm đúp một dòng để xem chi tiết.";
        filterPanel.Controls.Add(invoiceDatePicker);
        filterPanel.Controls.Add(exportButton);
        filterPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        filterPanel.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        filterPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
        filterPanel.Name = "filterPanel";
        filterPanel.Size = new System.Drawing.Size(1000, 56);
        filterPanel.TabIndex = 1;
        filterPanel.WrapContents = false;
        invoiceDatePicker.CalendarMonthBackground = System.Drawing.Color.White;
        invoiceDatePicker.CustomFormat = "dd/MM/yyyy";
        invoiceDatePicker.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        invoiceDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        invoiceDatePicker.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
        invoiceDatePicker.Name = "invoiceDatePicker";
        invoiceDatePicker.Size = new System.Drawing.Size(220, 24);
        invoiceDatePicker.TabIndex = 0;
        exportButton.BackColor = System.Drawing.Color.White;
        exportButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 230, 230);
        exportButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 246, 247);
        exportButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        exportButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        exportButton.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        exportButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        exportButton.Name = "exportButton";
        exportButton.Size = new System.Drawing.Size(132, 40);
        exportButton.TabIndex = 1;
        exportButton.Text = "Xuất hóa đơn";
        exportButton.UseVisualStyleBackColor = false;
        invoiceGrid.AllowUserToAddRows = false;
        invoiceGrid.AllowUserToDeleteRows = false;
        invoiceGrid.AllowUserToResizeRows = false;
        invoiceGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        invoiceGrid.BackgroundColor = System.Drawing.Color.White;
        invoiceGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        invoiceGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        invoiceGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
        invoiceGrid.ColumnHeadersHeight = 42;
        invoiceGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            codeColumn, customerColumn, courtColumn, timeColumn, amountColumn});
        codeColumn.HeaderText = "Mã hóa đơn";
        codeColumn.Name = "codeColumn";
        customerColumn.HeaderText = "Khách hàng";
        customerColumn.Name = "customerColumn";
        courtColumn.HeaderText = "Sân";
        courtColumn.Name = "courtColumn";
        timeColumn.HeaderText = "Thời gian";
        timeColumn.Name = "timeColumn";
        amountColumn.HeaderText = "Tổng tiền";
        amountColumn.Name = "amountColumn";
        invoiceGrid.DefaultCellStyle.BackColor = System.Drawing.Color.White;
        invoiceGrid.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        invoiceGrid.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
        invoiceGrid.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(230, 250, 247);
        invoiceGrid.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        invoiceGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        invoiceGrid.EnableHeadersVisualStyles = false;
        invoiceGrid.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        invoiceGrid.GridColor = System.Drawing.Color.FromArgb(224, 230, 230);
        invoiceGrid.MultiSelect = false;
        invoiceGrid.Name = "invoiceGrid";
        invoiceGrid.ReadOnly = true;
        invoiceGrid.RowHeadersVisible = false;
        invoiceGrid.RowTemplate.Height = 40;
        invoiceGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        invoiceGrid.TabIndex = 2;
        invoiceGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(244, 246, 247);
        invoiceGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        invoiceGrid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        invoiceGrid.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
        noteLabel.AutoSize = true;
        noteLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        noteLabel.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        noteLabel.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
        noteLabel.Name = "noteLabel";
        noteLabel.Text = "Dữ liệu và thao tác trong màn hình này chỉ để xem giao diện.";
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(245, 247, 247);
        ClientSize = new System.Drawing.Size(1080, 720);
        Controls.Add(pageRoot);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        Name = "InvoiceForm";
        Text = "Hóa đơn";
        ((System.ComponentModel.ISupportInitialize)invoiceGrid).EndInit();
        filterPanel.ResumeLayout(false);
        headingPanel.ResumeLayout(false);
        headingPanel.PerformLayout();
        pageBody.ResumeLayout(false);
        pageBody.PerformLayout();
        pageRoot.ResumeLayout(false);
        ResumeLayout(false);
    }

}
