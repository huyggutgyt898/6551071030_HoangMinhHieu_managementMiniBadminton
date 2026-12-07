#nullable disable

namespace BadmintonCourtManager;

partial class CheckInForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label titleLabel;
    private System.Windows.Forms.Label subtitleLabel;
    private System.Windows.Forms.Label courtLabel;
    private System.Windows.Forms.ComboBox courtComboBox;
    private System.Windows.Forms.Label customerLabel;
    private System.Windows.Forms.TextBox customerTextBox;
    private System.Windows.Forms.Label phoneLabel;
    private System.Windows.Forms.TextBox phoneTextBox;
    private System.Windows.Forms.Label startLabel;
    private System.Windows.Forms.DateTimePicker startDateTimePicker;
    private System.Windows.Forms.Button closeButton;
    private System.Windows.Forms.Button acceptButton;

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
        courtLabel = new System.Windows.Forms.Label();
        courtComboBox = new System.Windows.Forms.ComboBox();
        customerLabel = new System.Windows.Forms.Label();
        customerTextBox = new System.Windows.Forms.TextBox();
        phoneLabel = new System.Windows.Forms.Label();
        phoneTextBox = new System.Windows.Forms.TextBox();
        startLabel = new System.Windows.Forms.Label();
        startDateTimePicker = new System.Windows.Forms.DateTimePicker();
        closeButton = new System.Windows.Forms.Button();
        acceptButton = new System.Windows.Forms.Button();
        SuspendLayout();
        titleLabel.AutoSize = true;
        titleLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
        titleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        titleLabel.Location = new System.Drawing.Point(24, 22);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new System.Drawing.Size(159, 36);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Nhận sân 01";
        subtitleLabel.AutoSize = true;
        subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        subtitleLabel.Location = new System.Drawing.Point(26, 64);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new System.Drawing.Size(235, 17);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "Thông tin khách hàng và thời gian bắt đầu.";
        courtLabel.AutoSize = true;
        courtLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        courtLabel.Location = new System.Drawing.Point(24, 104);
        courtLabel.Name = "courtLabel";
        courtLabel.Size = new System.Drawing.Size(29, 17);
        courtLabel.TabIndex = 2;
        courtLabel.Text = "Sân";
        courtComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        courtComboBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        courtComboBox.Items.AddRange(new object[] { "Sân 01", "Sân 03", "Sân 05" });
        courtComboBox.Location = new System.Drawing.Point(24, 128);
        courtComboBox.Name = "courtComboBox";
        courtComboBox.Size = new System.Drawing.Size(452, 25);
        courtComboBox.TabIndex = 3;
        customerLabel.AutoSize = true;
        customerLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        customerLabel.Location = new System.Drawing.Point(24, 174);
        customerLabel.Name = "customerLabel";
        customerLabel.Size = new System.Drawing.Size(102, 17);
        customerLabel.TabIndex = 4;
        customerLabel.Text = "Tên khách hàng";
        customerTextBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        customerTextBox.Location = new System.Drawing.Point(24, 198);
        customerTextBox.Name = "customerTextBox";
        customerTextBox.PlaceholderText = "Nhập tên khách hàng";
        customerTextBox.Size = new System.Drawing.Size(452, 24);
        customerTextBox.TabIndex = 5;
        phoneLabel.AutoSize = true;
        phoneLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        phoneLabel.Location = new System.Drawing.Point(24, 244);
        phoneLabel.Name = "phoneLabel";
        phoneLabel.Size = new System.Drawing.Size(83, 17);
        phoneLabel.TabIndex = 6;
        phoneLabel.Text = "Số điện thoại";
        phoneTextBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        phoneTextBox.Location = new System.Drawing.Point(24, 268);
        phoneTextBox.Name = "phoneTextBox";
        phoneTextBox.PlaceholderText = "Nhập số điện thoại";
        phoneTextBox.Size = new System.Drawing.Size(452, 24);
        phoneTextBox.TabIndex = 7;
        startLabel.AutoSize = true;
        startLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        startLabel.Location = new System.Drawing.Point(24, 314);
        startLabel.Name = "startLabel";
        startLabel.Size = new System.Drawing.Size(67, 17);
        startLabel.TabIndex = 8;
        startLabel.Text = "Bắt đầu lúc";
        startDateTimePicker.CustomFormat = "dd/MM/yyyy  HH:mm";
        startDateTimePicker.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        startDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        startDateTimePicker.Location = new System.Drawing.Point(24, 338);
        startDateTimePicker.Name = "startDateTimePicker";
        startDateTimePicker.Size = new System.Drawing.Size(452, 24);
        startDateTimePicker.TabIndex = 9;
        closeButton.BackColor = System.Drawing.Color.White;
        closeButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 230, 230);
        closeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 246, 247);
        closeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        closeButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        closeButton.Location = new System.Drawing.Point(244, 436);
        closeButton.Name = "closeButton";
        closeButton.Size = new System.Drawing.Size(104, 40);
        closeButton.TabIndex = 10;
        closeButton.Text = "Đóng";
        closeButton.UseVisualStyleBackColor = false;
        acceptButton.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
        acceptButton.FlatAppearance.BorderSize = 0;
        acceptButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(13, 148, 136);
        acceptButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        acceptButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        acceptButton.ForeColor = System.Drawing.Color.White;
        acceptButton.Location = new System.Drawing.Point(356, 436);
        acceptButton.Name = "acceptButton";
        acceptButton.Size = new System.Drawing.Size(120, 40);
        acceptButton.TabIndex = 11;
        acceptButton.Text = "Nhận sân";
        acceptButton.UseVisualStyleBackColor = false;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.White;
        ClientSize = new System.Drawing.Size(500, 530);
        Controls.Add(acceptButton);
        Controls.Add(closeButton);
        Controls.Add(startDateTimePicker);
        Controls.Add(startLabel);
        Controls.Add(phoneTextBox);
        Controls.Add(phoneLabel);
        Controls.Add(customerTextBox);
        Controls.Add(customerLabel);
        Controls.Add(courtComboBox);
        Controls.Add(courtLabel);
        Controls.Add(subtitleLabel);
        Controls.Add(titleLabel);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CheckInForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Nhận sân";
        ResumeLayout(false);
        PerformLayout();
    }
}
