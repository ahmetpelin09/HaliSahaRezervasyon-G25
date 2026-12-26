#nullable disable

namespace HaliSaha.UI;

partial class FrmBaslangic
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label lblProjeBaslik;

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
        this.lblProjeBaslik = new System.Windows.Forms.Label();
        this.SuspendLayout();

        this.lblProjeBaslik.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblProjeBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblProjeBaslik.ForeColor = System.Drawing.Color.FromArgb(20, 83, 45);
        this.lblProjeBaslik.Location = new System.Drawing.Point(0, 0);
        this.lblProjeBaslik.Name = "lblProjeBaslik";
        this.lblProjeBaslik.Size = new System.Drawing.Size(784, 461);
        this.lblProjeBaslik.TabIndex = 0;
        this.lblProjeBaslik.Text = "Halı Saha Rezervasyon ve Kiralama Sistemi";
        this.lblProjeBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        this.ClientSize = new System.Drawing.Size(784, 461);
        this.Controls.Add(this.lblProjeBaslik);
        this.MinimumSize = new System.Drawing.Size(560, 340);
        this.Name = "FrmBaslangic";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Halı Saha Rezervasyon ve Kiralama Sistemi";
        this.ResumeLayout(false);
    }
}
