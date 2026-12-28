#nullable disable

namespace HaliSaha.UI.Forms;

partial class FrmTesisSecim
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblBaslik;
    private System.Windows.Forms.Label lblAltBaslik;
    private System.Windows.Forms.Panel pnlIcerik;
    private System.Windows.Forms.TableLayoutPanel tlpKartlar;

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
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.lblBaslik = new System.Windows.Forms.Label();
        this.lblAltBaslik = new System.Windows.Forms.Label();
        this.pnlIcerik = new System.Windows.Forms.Panel();
        this.tlpKartlar = new System.Windows.Forms.TableLayoutPanel();
        this.pnlHeader.SuspendLayout();
        this.pnlIcerik.SuspendLayout();
        this.SuspendLayout();

        this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(20, 83, 45);
        this.pnlHeader.Controls.Add(this.lblAltBaslik);
        this.pnlHeader.Controls.Add(this.lblBaslik);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Padding = new System.Windows.Forms.Padding(36, 20, 36, 16);
        this.pnlHeader.Size = new System.Drawing.Size(1044, 112);
        this.pnlHeader.TabIndex = 0;

        this.lblBaslik.AutoSize = true;
        this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblBaslik.ForeColor = System.Drawing.Color.White;
        this.lblBaslik.Location = new System.Drawing.Point(36, 22);
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Size = new System.Drawing.Size(526, 37);
        this.lblBaslik.TabIndex = 0;
        this.lblBaslik.Text = "Halı Saha Rezervasyon ve Kiralama Sistemi";

        this.lblAltBaslik.AutoSize = true;
        this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(209, 250, 229);
        this.lblAltBaslik.Location = new System.Drawing.Point(38, 66);
        this.lblAltBaslik.Name = "lblAltBaslik";
        this.lblAltBaslik.Size = new System.Drawing.Size(340, 19);
        this.lblAltBaslik.TabIndex = 1;
        this.lblAltBaslik.Text = "İşlem yapmak istediğiniz halı saha tesisini seçiniz";

        this.pnlIcerik.Controls.Add(this.tlpKartlar);
        this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlIcerik.Location = new System.Drawing.Point(0, 112);
        this.pnlIcerik.Name = "pnlIcerik";
        this.pnlIcerik.Padding = new System.Windows.Forms.Padding(36, 28, 36, 28);
        this.pnlIcerik.Size = new System.Drawing.Size(1044, 469);
        this.pnlIcerik.TabIndex = 1;

        this.tlpKartlar.ColumnCount = 3;
        this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
        this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
        this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
        this.tlpKartlar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpKartlar.Location = new System.Drawing.Point(36, 28);
        this.tlpKartlar.Name = "tlpKartlar";
        this.tlpKartlar.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
        this.tlpKartlar.RowCount = 1;
        this.tlpKartlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpKartlar.Size = new System.Drawing.Size(972, 413);
        this.tlpKartlar.TabIndex = 0;

        this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        this.ClientSize = new System.Drawing.Size(1044, 581);
        this.Controls.Add(this.pnlIcerik);
        this.Controls.Add(this.pnlHeader);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.MinimumSize = new System.Drawing.Size(920, 560);
        this.Name = "FrmTesisSecim";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Halı Saha Rezervasyon ve Kiralama Sistemi - Tesis Seçimi";
        this.Load += new System.EventHandler(this.FrmTesisSecim_Load);
        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        this.pnlIcerik.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
