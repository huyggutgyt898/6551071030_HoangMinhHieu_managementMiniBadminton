#nullable disable

namespace BadmintonCourtManager;

partial class CourtDetailsForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label titleLabel;
    private System.Windows.Forms.Label detailsLabel;
    private System.Windows.Forms.Label serviceHeadingLabel;
    private System.Windows.Forms.DataGridView servicesGrid;
    private System.Windows.Forms.DataGridViewTextBoxColumn serviceColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn quantityColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn amountColumn;
    private System.Windows.Forms.Label subtotalLabel;
    private System.Windows.Forms.Button addServiceButton;
    private System.Windows.Forms.Button closeButton;
    private System.Windows.Forms.Button paymentButton;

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
        titleLabel = new System.Windows.Forms.Label();
        detailsLabel = new System.Windows.Forms.Label();
        serviceHeadingLabel = new System.Windows.Forms.Label();
        servicesGrid = new System.Windows.Forms.DataGridView();
        serviceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        quantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        amountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        subtotalLabel = new System.Windows.Forms.Label();
        addServiceButton = new System.Windows.Forms.Button();
        closeButton = new System.Windows.Forms.Button();
        paymentButton = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)servicesGrid).BeginInit();
        SuspendLayout();
        titleLabel.AutoSize = true;
        titleLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
        titleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        titleLabel.Location = new System.Drawing.Point(24, 22);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new System.Drawing.Size(220, 36);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Sân 02 · Đang chơi";
        detailsLabel.AutoSize = true;
        detailsLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        detailsLabel.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        detailsLabel.Location = new System.Drawing.Point(26, 64);
        detailsLabel.Name = "detailsLabel";
        detailsLabel.Size = new System.Drawing.Size(257, 17);
        detailsLabel.TabIndex = 1;
        detailsLabel.Text = "Minh Anh  ·  Bắt đầu 07:10  ·  01 giờ 24 phút";
        serviceHeadingLabel.AutoSize = true;
        serviceHeadingLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        serviceHeadingLabel.Location = new System.Drawing.Point(24, 108);
        serviceHeadingLabel.Name = "serviceHeadingLabel";
        serviceHeadingLabel.Size = new System.Drawing.Size(118, 21);
        serviceHeadingLabel.TabIndex = 2;
        serviceHeadingLabel.Text = "Dịch vụ đã gọi";
        servicesGrid.AllowUserToAddRows = false;
        servicesGrid.AllowUserToDeleteRows = false;
        servicesGrid.AllowUserToResizeRows = false;
        servicesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        servicesGrid.BackgroundColor = System.Drawing.Color.White;
        servicesGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        servicesGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        servicesGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
        servicesGrid.ColumnHeadersHeight = 38;
        servicesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            serviceColumn, quantityColumn, amountColumn});
        serviceColumn.HeaderText = "Dịch vụ";
        serviceColumn.Name = "serviceColumn";
        quantityColumn.HeaderText = "Số lượng";
        quantityColumn.Name = "quantityColumn";
        amountColumn.HeaderText = "Thành tiền";
        amountColumn.Name = "amountColumn";
        servicesGrid.DefaultCellStyle.BackColor = System.Drawing.Color.White;
        servicesGrid.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        servicesGrid.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(230, 250, 247);
        servicesGrid.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        servicesGrid.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        servicesGrid.GridColor = System.Drawing.Color.FromArgb(224, 230, 230);
        servicesGrid.Location = new System.Drawing.Point(24, 140);
        servicesGrid.MultiSelect = false;
        servicesGrid.Name = "servicesGrid";
        servicesGrid.ReadOnly = true;
        servicesGrid.RowHeadersVisible = false;
        servicesGrid.RowTemplate.Height = 36;
        servicesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        servicesGrid.Size = new System.Drawing.Size(532, 140);
        servicesGrid.TabIndex = 3;
        servicesGrid.EnableHeadersVisualStyles = false;
        servicesGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(244, 246, 247);
        servicesGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        servicesGrid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        subtotalLabel.AutoSize = true;
        subtotalLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        subtotalLabel.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        subtotalLabel.Location = new System.Drawing.Point(24, 294);
        subtotalLabel.Name = "subtotalLabel";
        subtotalLabel.Size = new System.Drawing.Size(174, 21);
        subtotalLabel.TabIndex = 4;
        subtotalLabel.Text = "Tạm tính: 126.000 ₫";
        addServiceButton.BackColor = System.Drawing.Color.White;
        addServiceButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 230, 230);
        addServiceButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 246, 247);
        addServiceButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        addServiceButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        addServiceButton.Location = new System.Drawing.Point(24, 336);
        addServiceButton.Name = "addServiceButton";
        addServiceButton.Size = new System.Drawing.Size(136, 40);
        addServiceButton.TabIndex = 5;
        addServiceButton.Text = "Thêm dịch vụ";
        addServiceButton.UseVisualStyleBackColor = false;
        closeButton.BackColor = System.Drawing.Color.White;
        closeButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 230, 230);
        closeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 246, 247);
        closeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        closeButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        closeButton.Location = new System.Drawing.Point(328, 446);
        closeButton.Name = "closeButton";
        closeButton.Size = new System.Drawing.Size(104, 40);
        closeButton.TabIndex = 6;
        closeButton.Text = "Đóng";
        closeButton.UseVisualStyleBackColor = false;
        paymentButton.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
        paymentButton.FlatAppearance.BorderSize = 0;
        paymentButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(13, 148, 136);
        paymentButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        paymentButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        paymentButton.ForeColor = System.Drawing.Color.White;
        paymentButton.Location = new System.Drawing.Point(440, 446);
        paymentButton.Name = "paymentButton";
        paymentButton.Size = new System.Drawing.Size(116, 40);
        paymentButton.TabIndex = 7;
        paymentButton.Text = "Thanh toán";
        paymentButton.UseVisualStyleBackColor = false;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.White;
        ClientSize = new System.Drawing.Size(580, 540);
        Controls.Add(paymentButton);
        Controls.Add(closeButton);
        Controls.Add(addServiceButton);
        Controls.Add(subtotalLabel);
        Controls.Add(servicesGrid);
        Controls.Add(serviceHeadingLabel);
        Controls.Add(detailsLabel);
        Controls.Add(titleLabel);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CourtDetailsForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Chi tiết sân";
        ((System.ComponentModel.ISupportInitialize)servicesGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
