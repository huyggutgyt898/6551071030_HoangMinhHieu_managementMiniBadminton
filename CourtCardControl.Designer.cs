#nullable disable

namespace BadmintonCourtManager;

partial class CourtCardControl
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.TableLayoutPanel cardLayout;
    private System.Windows.Forms.TableLayoutPanel headerLayout;
    private System.Windows.Forms.Label courtNumberLabel;
    private System.Windows.Forms.Label statusLabel;
    private System.Windows.Forms.Label customerLabel;
    private System.Windows.Forms.Label detailsLabel;
    private System.Windows.Forms.Button actionButton;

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
        cardLayout = new System.Windows.Forms.TableLayoutPanel();
        headerLayout = new System.Windows.Forms.TableLayoutPanel();
        courtNumberLabel = new System.Windows.Forms.Label();
        statusLabel = new System.Windows.Forms.Label();
        customerLabel = new System.Windows.Forms.Label();
        detailsLabel = new System.Windows.Forms.Label();
        actionButton = new System.Windows.Forms.Button();
        cardLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        SuspendLayout();
        cardLayout.BackColor = System.Drawing.Color.White;
        cardLayout.ColumnCount = 1;
        cardLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        cardLayout.Controls.Add(headerLayout, 0, 0);
        cardLayout.Controls.Add(customerLabel, 0, 1);
        cardLayout.Controls.Add(detailsLabel, 0, 2);
        cardLayout.Controls.Add(actionButton, 0, 3);
        cardLayout.Dock = System.Windows.Forms.DockStyle.Fill;
        cardLayout.Margin = System.Windows.Forms.Padding.Empty;
        cardLayout.Padding = new System.Windows.Forms.Padding(6);
        cardLayout.RowCount = 4;
        cardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
        cardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
        cardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
        cardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
        cardLayout.Size = new System.Drawing.Size(320, 158);
        cardLayout.TabIndex = 0;
        headerLayout.BackColor = System.Drawing.Color.White;
        headerLayout.ColumnCount = 2;
        headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        headerLayout.Controls.Add(courtNumberLabel, 0, 0);
        headerLayout.Controls.Add(statusLabel, 1, 0);
        headerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
        headerLayout.Margin = System.Windows.Forms.Padding.Empty;
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        courtNumberLabel.AutoSize = true;
        courtNumberLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        courtNumberLabel.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        courtNumberLabel.Location = new System.Drawing.Point(3, 0);
        courtNumberLabel.Name = "courtNumberLabel";
        courtNumberLabel.Size = new System.Drawing.Size(50, 17);
        courtNumberLabel.TabIndex = 0;
        courtNumberLabel.Text = "Sân 01";
        statusLabel.AutoSize = true;
        statusLabel.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
        statusLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        statusLabel.ForeColor = System.Drawing.Color.FromArgb(0, 122, 85);
        statusLabel.Margin = new System.Windows.Forms.Padding(0);
        statusLabel.Name = "statusLabel";
        statusLabel.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        statusLabel.Size = new System.Drawing.Size(44, 23);
        statusLabel.TabIndex = 1;
        statusLabel.Text = "Trống";
        statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        customerLabel.Dock = System.Windows.Forms.DockStyle.Fill;
        customerLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        customerLabel.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        customerLabel.Margin = System.Windows.Forms.Padding.Empty;
        customerLabel.Name = "customerLabel";
        customerLabel.Size = new System.Drawing.Size(294, 30);
        customerLabel.TabIndex = 1;
        customerLabel.Text = "Sẵn sàng nhận khách";
        customerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        detailsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
        detailsLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        detailsLabel.ForeColor = System.Drawing.Color.FromArgb(102, 113, 116);
        detailsLabel.Margin = System.Windows.Forms.Padding.Empty;
        detailsLabel.Name = "detailsLabel";
        detailsLabel.Size = new System.Drawing.Size(294, 40);
        detailsLabel.TabIndex = 2;
        actionButton.BackColor = System.Drawing.Color.White;
        actionButton.Dock = System.Windows.Forms.DockStyle.Fill;
        actionButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 230, 230);
        actionButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 246, 247);
        actionButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        actionButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        actionButton.ForeColor = System.Drawing.Color.FromArgb(35, 43, 45);
        actionButton.Margin = System.Windows.Forms.Padding.Empty;
        actionButton.Name = "actionButton";
        actionButton.Size = new System.Drawing.Size(294, 34);
        actionButton.TabIndex = 3;
        actionButton.Text = "Nhận sân";
        actionButton.UseVisualStyleBackColor = false;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.White;
        BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        Controls.Add(cardLayout);
        Name = "CourtCardControl";
        Size = new System.Drawing.Size(320, 158);
        cardLayout.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        ResumeLayout(false);
    }
}
