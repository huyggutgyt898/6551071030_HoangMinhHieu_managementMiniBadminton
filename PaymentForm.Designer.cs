#nullable disable

namespace BadmintonCourtManager;

partial class PaymentForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label titleLabel;
    private System.Windows.Forms.Label subtitleLabel;
    private System.Windows.Forms.DataGridView paymentGrid;
    private System.Windows.Forms.DataGridViewTextBoxColumn itemColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn detailColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn amountColumn;
    private System.Windows.Forms.Label totalLabel;
    private System.Windows.Forms.Button exportButton;
    private System.Windows.Forms.Button completeButton;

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
        subtitleLabel = new System.Windows.Forms.Label();
        paymentGrid = new System.Windows.Forms.DataGridView();
        itemColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        detailColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        amountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        totalLabel = new System.Windows.Forms.Label();
        exportButton = new System.Windows.Forms.Button();
        completeButton = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)paymentGrid).BeginInit();
        SuspendLayout();
        titleLabel.AutoSize = true;
        titleLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
        titleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        titleLabel.Location = new System.Drawing.Point(24, 22);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new System.Drawing.Size(205, 36);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Hóa đơn thanh toán";
        subtitleLabel.AutoSize = true;
        subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        subtitleLabel.Location = new System.Drawing.Point(26, 64);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new System.Drawing.Size(189, 17);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "Sân 02  ·  Khách: Minh Anh";
        paymentGrid.AllowUserToAddRows = false;
        paymentGrid.AllowUserToDeleteRows = false;
        paymentGrid.AllowUserToResizeRows = false;
        paymentGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        paymentGrid.BackgroundColor = System.Drawing.Color.White;
        paymentGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        paymentGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        paymentGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
        paymentGrid.ColumnHeadersHeight = 42;
        paymentGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            itemColumn, detailColumn, amountColumn});
        itemColumn.HeaderText = "Khoản thu";
        itemColumn.Name = "itemColumn";
        detailColumn.HeaderText = "Chi tiết";
        detailColumn.Name = "detailColumn";
        amountColumn.HeaderText = "Thành tiền";
        amountColumn.Name = "amountColumn";
        paymentGrid.DefaultCellStyle.BackColor = System.Drawing.Color.White;
        paymentGrid.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        paymentGrid.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(230, 250, 247);
        paymentGrid.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        paymentGrid.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        paymentGrid.GridColor = System.Drawing.Color.FromArgb(224, 230, 230);
        paymentGrid.Location = new System.Drawing.Point(24, 102);
        paymentGrid.MultiSelect = false;
        paymentGrid.Name = "paymentGrid";
        paymentGrid.ReadOnly = true;
        paymentGrid.RowHeadersVisible = false;
        paymentGrid.RowTemplate.Height = 40;
        paymentGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        paymentGrid.Size = new System.Drawing.Size(532, 180);
        paymentGrid.TabIndex = 2;
        paymentGrid.EnableHeadersVisualStyles = false;
        paymentGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(244, 246, 247);
        paymentGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        paymentGrid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        totalLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
        totalLabel.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        totalLabel.Location = new System.Drawing.Point(24, 306);
        totalLabel.Name = "totalLabel";
        totalLabel.Size = new System.Drawing.Size(532, 50);
        totalLabel.TabIndex = 3;
        totalLabel.Text = "Tổng cộng     126.000 ₫";
        totalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        exportButton.BackColor = System.Drawing.Color.White;
        exportButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 230, 230);
        exportButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 246, 247);
        exportButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        exportButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        exportButton.Location = new System.Drawing.Point(272, 476);
        exportButton.Name = "exportButton";
        exportButton.Size = new System.Drawing.Size(132, 40);
        exportButton.TabIndex = 4;
        exportButton.Text = "Xuất hóa đơn";
        exportButton.UseVisualStyleBackColor = false;
        completeButton.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
        completeButton.FlatAppearance.BorderSize = 0;
        completeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(13, 148, 136);
        completeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        completeButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        completeButton.ForeColor = System.Drawing.Color.White;
        completeButton.Location = new System.Drawing.Point(412, 476);
        completeButton.Name = "completeButton";
        completeButton.Size = new System.Drawing.Size(144, 40);
        completeButton.TabIndex = 5;
        completeButton.Text = "Hoàn tất thanh toán";
        completeButton.UseVisualStyleBackColor = false;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.White;
        ClientSize = new System.Drawing.Size(580, 590);
        Controls.Add(completeButton);
        Controls.Add(exportButton);
        Controls.Add(totalLabel);
        Controls.Add(paymentGrid);
        Controls.Add(subtitleLabel);
        Controls.Add(titleLabel);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PaymentForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Thanh toán";
        ((System.ComponentModel.ISupportInitialize)paymentGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
