#nullable disable

namespace BadmintonCourtManager;

partial class InvoiceDetailsForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label titleLabel;
    private System.Windows.Forms.Label codeLabel;
    private System.Windows.Forms.Label customerLabel;
    private System.Windows.Forms.Label customerValueLabel;
    private System.Windows.Forms.Label courtLabel;
    private System.Windows.Forms.Label courtValueLabel;
    private System.Windows.Forms.Label timeLabel;
    private System.Windows.Forms.Label timeValueLabel;
    private System.Windows.Forms.Label totalLabel;
    private System.Windows.Forms.Button exportButton;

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
        codeLabel = new System.Windows.Forms.Label();
        customerLabel = new System.Windows.Forms.Label();
        customerValueLabel = new System.Windows.Forms.Label();
        courtLabel = new System.Windows.Forms.Label();
        courtValueLabel = new System.Windows.Forms.Label();
        timeLabel = new System.Windows.Forms.Label();
        timeValueLabel = new System.Windows.Forms.Label();
        totalLabel = new System.Windows.Forms.Label();
        exportButton = new System.Windows.Forms.Button();
        SuspendLayout();
        titleLabel.AutoSize = true;
        titleLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
        titleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        titleLabel.Location = new System.Drawing.Point(24, 22);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new System.Drawing.Size(211, 36);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Chi tiết hóa đơn";
        codeLabel.AutoSize = true;
        codeLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        codeLabel.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        codeLabel.Location = new System.Drawing.Point(26, 64);
        codeLabel.Name = "codeLabel";
        codeLabel.Size = new System.Drawing.Size(54, 17);
        codeLabel.TabIndex = 1;
        codeLabel.Text = "HD-001";
        customerLabel.AutoSize = true;
        customerLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        customerLabel.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        customerLabel.Location = new System.Drawing.Point(24, 112);
        customerLabel.Name = "customerLabel";
        customerLabel.Size = new System.Drawing.Size(68, 15);
        customerLabel.TabIndex = 2;
        customerLabel.Text = "Khách hàng";
        customerValueLabel.AutoSize = true;
        customerValueLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        customerValueLabel.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        customerValueLabel.Location = new System.Drawing.Point(220, 110);
        customerValueLabel.Name = "customerValueLabel";
        customerValueLabel.Size = new System.Drawing.Size(100, 17);
        customerValueLabel.TabIndex = 3;
        customerValueLabel.Text = "Nguyễn Gia Hân";
        courtLabel.AutoSize = true;
        courtLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        courtLabel.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        courtLabel.Location = new System.Drawing.Point(24, 154);
        courtLabel.Name = "courtLabel";
        courtLabel.Size = new System.Drawing.Size(23, 15);
        courtLabel.TabIndex = 4;
        courtLabel.Text = "Sân";
        courtValueLabel.AutoSize = true;
        courtValueLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        courtValueLabel.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        courtValueLabel.Location = new System.Drawing.Point(220, 152);
        courtValueLabel.Name = "courtValueLabel";
        courtValueLabel.Size = new System.Drawing.Size(42, 17);
        courtValueLabel.TabIndex = 5;
        courtValueLabel.Text = "Sân 01";
        timeLabel.AutoSize = true;
        timeLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        timeLabel.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        timeLabel.Location = new System.Drawing.Point(24, 196);
        timeLabel.Name = "timeLabel";
        timeLabel.Size = new System.Drawing.Size(59, 15);
        timeLabel.TabIndex = 6;
        timeLabel.Text = "Thời gian";
        timeValueLabel.AutoSize = true;
        timeValueLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        timeValueLabel.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        timeValueLabel.Location = new System.Drawing.Point(220, 194);
        timeValueLabel.Name = "timeValueLabel";
        timeValueLabel.Size = new System.Drawing.Size(35, 17);
        timeValueLabel.TabIndex = 7;
        timeValueLabel.Text = "08:20";
        totalLabel.AutoSize = true;
        totalLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        totalLabel.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        totalLabel.Location = new System.Drawing.Point(24, 250);
        totalLabel.Name = "totalLabel";
        totalLabel.Size = new System.Drawing.Size(230, 21);
        totalLabel.TabIndex = 8;
        totalLabel.Text = "Tổng tiền     126.000 ₫";
        exportButton.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
        exportButton.FlatAppearance.BorderSize = 0;
        exportButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(13, 148, 136);
        exportButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        exportButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        exportButton.ForeColor = System.Drawing.Color.White;
        exportButton.Location = new System.Drawing.Point(344, 300);
        exportButton.Name = "exportButton";
        exportButton.Size = new System.Drawing.Size(152, 40);
        exportButton.TabIndex = 9;
        exportButton.Text = "Xuất hóa đơn";
        exportButton.UseVisualStyleBackColor = false;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.White;
        ClientSize = new System.Drawing.Size(520, 390);
        Controls.Add(exportButton);
        Controls.Add(totalLabel);
        Controls.Add(timeValueLabel);
        Controls.Add(timeLabel);
        Controls.Add(courtValueLabel);
        Controls.Add(courtLabel);
        Controls.Add(customerValueLabel);
        Controls.Add(customerLabel);
        Controls.Add(codeLabel);
        Controls.Add(titleLabel);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "InvoiceDetailsForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Chi tiết hóa đơn";
        ResumeLayout(false);
        PerformLayout();
    }
}
