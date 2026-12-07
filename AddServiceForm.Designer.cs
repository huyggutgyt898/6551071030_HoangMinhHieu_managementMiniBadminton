#nullable disable

namespace BadmintonCourtManager;

partial class AddServiceForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label titleLabel;
    private System.Windows.Forms.Label serviceLabel;
    private System.Windows.Forms.ComboBox serviceComboBox;
    private System.Windows.Forms.Label quantityLabel;
    private System.Windows.Forms.NumericUpDown quantityInput;
    private System.Windows.Forms.Button closeButton;
    private System.Windows.Forms.Button addButton;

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
        serviceLabel = new System.Windows.Forms.Label();
        serviceComboBox = new System.Windows.Forms.ComboBox();
        quantityLabel = new System.Windows.Forms.Label();
        quantityInput = new System.Windows.Forms.NumericUpDown();
        closeButton = new System.Windows.Forms.Button();
        addButton = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)quantityInput).BeginInit();
        SuspendLayout();
        titleLabel.AutoSize = true;
        titleLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
        titleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        titleLabel.Location = new System.Drawing.Point(24, 22);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new System.Drawing.Size(179, 36);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Thêm dịch vụ";
        serviceLabel.AutoSize = true;
        serviceLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        serviceLabel.Location = new System.Drawing.Point(24, 90);
        serviceLabel.Name = "serviceLabel";
        serviceLabel.Size = new System.Drawing.Size(58, 17);
        serviceLabel.TabIndex = 1;
        serviceLabel.Text = "Dịch vụ";
        serviceComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        serviceComboBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        serviceComboBox.Items.AddRange(new object[] {
            "Nước suối · 10.000 ₫",
            "Trà đá · 15.000 ₫",
            "Ống cầu · 12.000 ₫",
            "Thuê vợt · 20.000 ₫"});
        serviceComboBox.SelectedIndex = 0;
        serviceComboBox.Location = new System.Drawing.Point(24, 114);
        serviceComboBox.Name = "serviceComboBox";
        serviceComboBox.Size = new System.Drawing.Size(412, 25);
        serviceComboBox.TabIndex = 2;
        quantityLabel.AutoSize = true;
        quantityLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        quantityLabel.Location = new System.Drawing.Point(24, 166);
        quantityLabel.Name = "quantityLabel";
        quantityLabel.Size = new System.Drawing.Size(59, 17);
        quantityLabel.TabIndex = 3;
        quantityLabel.Text = "Số lượng";
        quantityInput.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        quantityInput.Location = new System.Drawing.Point(24, 190);
        quantityInput.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
        quantityInput.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        quantityInput.Name = "quantityInput";
        quantityInput.Size = new System.Drawing.Size(412, 24);
        quantityInput.TabIndex = 4;
        quantityInput.Value = new decimal(new int[] { 1, 0, 0, 0 });
        closeButton.BackColor = System.Drawing.Color.White;
        closeButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 230, 230);
        closeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 246, 247);
        closeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        closeButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        closeButton.Location = new System.Drawing.Point(208, 274);
        closeButton.Name = "closeButton";
        closeButton.Size = new System.Drawing.Size(104, 40);
        closeButton.TabIndex = 5;
        closeButton.Text = "Đóng";
        closeButton.UseVisualStyleBackColor = false;
        addButton.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
        addButton.FlatAppearance.BorderSize = 0;
        addButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(13, 148, 136);
        addButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        addButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        addButton.ForeColor = System.Drawing.Color.White;
        addButton.Location = new System.Drawing.Point(320, 274);
        addButton.Name = "addButton";
        addButton.Size = new System.Drawing.Size(148, 40);
        addButton.TabIndex = 6;
        addButton.Text = "Thêm vào hóa đơn";
        addButton.UseVisualStyleBackColor = false;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.White;
        ClientSize = new System.Drawing.Size(460, 360);
        Controls.Add(addButton);
        Controls.Add(closeButton);
        Controls.Add(quantityInput);
        Controls.Add(quantityLabel);
        Controls.Add(serviceComboBox);
        Controls.Add(serviceLabel);
        Controls.Add(titleLabel);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AddServiceForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Thêm dịch vụ";
        ((System.ComponentModel.ISupportInitialize)quantityInput).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
