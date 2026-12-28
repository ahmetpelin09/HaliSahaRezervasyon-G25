#nullable disable

namespace HaliSaha.UI.Forms;

partial class FrmRezervasyonGuncelle
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblHeader;
    private System.Windows.Forms.TableLayoutPanel tlpAna;
    private System.Windows.Forms.GroupBox grpSlot;
    private System.Windows.Forms.TableLayoutPanel tlpSlot;
    private System.Windows.Forms.Label lblTesis;
    private System.Windows.Forms.ComboBox cmbTesis;
    private System.Windows.Forms.Label lblSaha;
    private System.Windows.Forms.ComboBox cmbSaha;
    private System.Windows.Forms.Label lblTarih;
    private System.Windows.Forms.DateTimePicker dtpTarih;
    private System.Windows.Forms.ListBox lstSaatler;
    private System.Windows.Forms.TableLayoutPanel tlpSag;
    private System.Windows.Forms.GroupBox grpMusteri;
    private System.Windows.Forms.TableLayoutPanel tlpMusteri;
    private System.Windows.Forms.Label lblMusteri;
    private System.Windows.Forms.ComboBox cmbMusteri;
    private System.Windows.Forms.Label lblNotlar;
    private System.Windows.Forms.TextBox txtNotlar;
    private System.Windows.Forms.GroupBox grpEkipman;
    private System.Windows.Forms.TableLayoutPanel tlpEkipman;
    private System.Windows.Forms.Panel pnlOzet;
    private System.Windows.Forms.Label lblOzet;
    private System.Windows.Forms.FlowLayoutPanel flpButonlar;
    private System.Windows.Forms.Button btnKaydet;
    private System.Windows.Forms.Button btnIptal;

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
        this.lblHeader = new System.Windows.Forms.Label();
        this.tlpAna = new System.Windows.Forms.TableLayoutPanel();
        this.grpSlot = new System.Windows.Forms.GroupBox();
        this.tlpSlot = new System.Windows.Forms.TableLayoutPanel();
        this.lblTesis = new System.Windows.Forms.Label();
        this.cmbTesis = new System.Windows.Forms.ComboBox();
        this.lblSaha = new System.Windows.Forms.Label();
        this.cmbSaha = new System.Windows.Forms.ComboBox();
        this.lblTarih = new System.Windows.Forms.Label();
        this.dtpTarih = new System.Windows.Forms.DateTimePicker();
        this.lstSaatler = new System.Windows.Forms.ListBox();
        this.tlpSag = new System.Windows.Forms.TableLayoutPanel();
        this.grpMusteri = new System.Windows.Forms.GroupBox();
        this.tlpMusteri = new System.Windows.Forms.TableLayoutPanel();
        this.lblMusteri = new System.Windows.Forms.Label();
        this.cmbMusteri = new System.Windows.Forms.ComboBox();
        this.lblNotlar = new System.Windows.Forms.Label();
        this.txtNotlar = new System.Windows.Forms.TextBox();
        this.grpEkipman = new System.Windows.Forms.GroupBox();
        this.tlpEkipman = new System.Windows.Forms.TableLayoutPanel();
        this.pnlOzet = new System.Windows.Forms.Panel();
        this.flpButonlar = new System.Windows.Forms.FlowLayoutPanel();
        this.btnKaydet = new System.Windows.Forms.Button();
        this.btnIptal = new System.Windows.Forms.Button();
        this.lblOzet = new System.Windows.Forms.Label();
        this.pnlHeader.SuspendLayout();
        this.tlpAna.SuspendLayout();
        this.grpSlot.SuspendLayout();
        this.tlpSlot.SuspendLayout();
        this.tlpSag.SuspendLayout();
        this.grpMusteri.SuspendLayout();
        this.tlpMusteri.SuspendLayout();
        this.grpEkipman.SuspendLayout();
        this.pnlOzet.SuspendLayout();
        this.flpButonlar.SuspendLayout();
        this.SuspendLayout();

        this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 64, 175);
        this.pnlHeader.Controls.Add(this.lblHeader);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
        this.pnlHeader.Size = new System.Drawing.Size(904, 56);
        this.pnlHeader.TabIndex = 0;

        this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
        this.lblHeader.ForeColor = System.Drawing.Color.White;
        this.lblHeader.Location = new System.Drawing.Point(20, 0);
        this.lblHeader.Name = "lblHeader";
        this.lblHeader.Size = new System.Drawing.Size(864, 56);
        this.lblHeader.TabIndex = 0;
        this.lblHeader.Text = "Rezervasyon Güncelleme";
        this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.tlpAna.ColumnCount = 2;
        this.tlpAna.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
        this.tlpAna.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
        this.tlpAna.Controls.Add(this.grpSlot, 0, 0);
        this.tlpAna.Controls.Add(this.tlpSag, 1, 0);
        this.tlpAna.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpAna.Location = new System.Drawing.Point(0, 56);
        this.tlpAna.Name = "tlpAna";
        this.tlpAna.Padding = new System.Windows.Forms.Padding(16);
        this.tlpAna.RowCount = 1;
        this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpAna.Size = new System.Drawing.Size(904, 525);
        this.tlpAna.TabIndex = 1;

        this.grpSlot.BackColor = System.Drawing.Color.White;
        this.grpSlot.Controls.Add(this.tlpSlot);
        this.grpSlot.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpSlot.Location = new System.Drawing.Point(19, 19);
        this.grpSlot.Name = "grpSlot";
        this.grpSlot.Padding = new System.Windows.Forms.Padding(12);
        this.grpSlot.Size = new System.Drawing.Size(412, 487);
        this.grpSlot.TabIndex = 0;
        this.grpSlot.TabStop = false;
        this.grpSlot.Text = "Tesis, Saha, Tarih ve Saat Dilimi";

        this.tlpSlot.ColumnCount = 2;
        this.tlpSlot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 85F));
        this.tlpSlot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpSlot.Controls.Add(this.lblTesis, 0, 0);
        this.tlpSlot.Controls.Add(this.cmbTesis, 1, 0);
        this.tlpSlot.Controls.Add(this.lblSaha, 0, 1);
        this.tlpSlot.Controls.Add(this.cmbSaha, 1, 1);
        this.tlpSlot.Controls.Add(this.lblTarih, 0, 2);
        this.tlpSlot.Controls.Add(this.dtpTarih, 1, 2);
        this.tlpSlot.Controls.Add(this.lstSaatler, 0, 3);
        this.tlpSlot.SetColumnSpan(this.lstSaatler, 2);
        this.tlpSlot.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpSlot.Location = new System.Drawing.Point(12, 29);
        this.tlpSlot.Name = "tlpSlot";
        this.tlpSlot.RowCount = 4;
        this.tlpSlot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tlpSlot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tlpSlot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tlpSlot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpSlot.Size = new System.Drawing.Size(388, 446);
        this.tlpSlot.TabIndex = 0;

        this.lblTesis.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTesis.Location = new System.Drawing.Point(3, 0);
        this.lblTesis.Name = "lblTesis";
        this.lblTesis.Size = new System.Drawing.Size(79, 36);
        this.lblTesis.TabIndex = 0;
        this.lblTesis.Text = "Tesis:";
        this.lblTesis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.cmbTesis.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbTesis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbTesis.FormattingEnabled = true;
        this.cmbTesis.Location = new System.Drawing.Point(88, 3);
        this.cmbTesis.Name = "cmbTesis";
        this.cmbTesis.Size = new System.Drawing.Size(297, 25);
        this.cmbTesis.TabIndex = 1;
        this.cmbTesis.SelectedIndexChanged += new System.EventHandler(this.CmbTesis_SelectedIndexChanged);

        this.lblSaha.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblSaha.Location = new System.Drawing.Point(3, 36);
        this.lblSaha.Name = "lblSaha";
        this.lblSaha.Size = new System.Drawing.Size(79, 36);
        this.lblSaha.TabIndex = 2;
        this.lblSaha.Text = "Saha:";
        this.lblSaha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.cmbSaha.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbSaha.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbSaha.FormattingEnabled = true;
        this.cmbSaha.Location = new System.Drawing.Point(88, 39);
        this.cmbSaha.Name = "cmbSaha";
        this.cmbSaha.Size = new System.Drawing.Size(297, 25);
        this.cmbSaha.TabIndex = 3;
        this.cmbSaha.SelectedIndexChanged += new System.EventHandler(this.CmbSaha_SelectedIndexChanged);

        this.lblTarih.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTarih.Location = new System.Drawing.Point(3, 72);
        this.lblTarih.Name = "lblTarih";
        this.lblTarih.Size = new System.Drawing.Size(79, 36);
        this.lblTarih.TabIndex = 4;
        this.lblTarih.Text = "Tarih:";
        this.lblTarih.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.dtpTarih.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpTarih.Location = new System.Drawing.Point(88, 75);
        this.dtpTarih.Name = "dtpTarih";
        this.dtpTarih.Size = new System.Drawing.Size(297, 24);
        this.dtpTarih.TabIndex = 5;
        this.dtpTarih.ValueChanged += new System.EventHandler(this.DtpTarih_ValueChanged);

        this.lstSaatler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lstSaatler.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lstSaatler.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
        this.lstSaatler.FormattingEnabled = true;
        this.lstSaatler.ItemHeight = 28;
        this.lstSaatler.Location = new System.Drawing.Point(3, 111);
        this.lstSaatler.Name = "lstSaatler";
        this.lstSaatler.Size = new System.Drawing.Size(382, 332);
        this.lstSaatler.TabIndex = 6;
        this.lstSaatler.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.LstSaatler_DrawItem);
        this.lstSaatler.SelectedIndexChanged += new System.EventHandler(this.LstSaatler_SelectedIndexChanged);

        this.tlpSag.ColumnCount = 1;
        this.tlpSag.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpSag.Controls.Add(this.grpMusteri, 0, 0);
        this.tlpSag.Controls.Add(this.grpEkipman, 0, 1);
        this.tlpSag.Controls.Add(this.pnlOzet, 0, 2);
        this.tlpSag.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpSag.Location = new System.Drawing.Point(446, 16);
        this.tlpSag.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
        this.tlpSag.Name = "tlpSag";
        this.tlpSag.RowCount = 3;
        this.tlpSag.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 118F));
        this.tlpSag.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpSag.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 115F));
        this.tlpSag.Size = new System.Drawing.Size(442, 493);
        this.tlpSag.TabIndex = 1;

        this.grpMusteri.BackColor = System.Drawing.Color.White;
        this.grpMusteri.Controls.Add(this.tlpMusteri);
        this.grpMusteri.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpMusteri.Location = new System.Drawing.Point(3, 3);
        this.grpMusteri.Name = "grpMusteri";
        this.grpMusteri.Padding = new System.Windows.Forms.Padding(10);
        this.grpMusteri.Size = new System.Drawing.Size(436, 112);
        this.grpMusteri.TabIndex = 0;
        this.grpMusteri.TabStop = false;
        this.grpMusteri.Text = "Müşteri ve Notlar";

        this.tlpMusteri.ColumnCount = 2;
        this.tlpMusteri.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tlpMusteri.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpMusteri.Controls.Add(this.lblMusteri, 0, 0);
        this.tlpMusteri.Controls.Add(this.cmbMusteri, 1, 0);
        this.tlpMusteri.Controls.Add(this.lblNotlar, 0, 1);
        this.tlpMusteri.Controls.Add(this.txtNotlar, 1, 1);
        this.tlpMusteri.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpMusteri.Location = new System.Drawing.Point(10, 27);
        this.tlpMusteri.Name = "tlpMusteri";
        this.tlpMusteri.RowCount = 2;
        this.tlpMusteri.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tlpMusteri.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpMusteri.Size = new System.Drawing.Size(416, 75);
        this.tlpMusteri.TabIndex = 0;

        this.lblMusteri.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblMusteri.Location = new System.Drawing.Point(3, 0);
        this.lblMusteri.Name = "lblMusteri";
        this.lblMusteri.Size = new System.Drawing.Size(74, 36);
        this.lblMusteri.TabIndex = 0;
        this.lblMusteri.Text = "Müşteri:";
        this.lblMusteri.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.cmbMusteri.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbMusteri.FormattingEnabled = true;
        this.cmbMusteri.Location = new System.Drawing.Point(83, 3);
        this.cmbMusteri.Name = "cmbMusteri";
        this.cmbMusteri.Size = new System.Drawing.Size(330, 25);
        this.cmbMusteri.TabIndex = 1;

        this.lblNotlar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblNotlar.Location = new System.Drawing.Point(3, 36);
        this.lblNotlar.Name = "lblNotlar";
        this.lblNotlar.Size = new System.Drawing.Size(74, 39);
        this.lblNotlar.TabIndex = 2;
        this.lblNotlar.Text = "Notlar:";

        this.txtNotlar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtNotlar.Location = new System.Drawing.Point(83, 39);
        this.txtNotlar.Multiline = true;
        this.txtNotlar.Name = "txtNotlar";
        this.txtNotlar.Size = new System.Drawing.Size(330, 33);
        this.txtNotlar.TabIndex = 3;

        this.grpEkipman.BackColor = System.Drawing.Color.White;
        this.grpEkipman.Controls.Add(this.tlpEkipman);
        this.grpEkipman.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpEkipman.Location = new System.Drawing.Point(3, 121);
        this.grpEkipman.Name = "grpEkipman";
        this.grpEkipman.Padding = new System.Windows.Forms.Padding(10);
        this.grpEkipman.Size = new System.Drawing.Size(436, 254);
        this.grpEkipman.TabIndex = 1;
        this.grpEkipman.TabStop = false;
        this.grpEkipman.Text = "Ekipman Seçimi";

        this.tlpEkipman.AutoScroll = true;
        this.tlpEkipman.ColumnCount = 3;
        this.tlpEkipman.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
        this.tlpEkipman.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
        this.tlpEkipman.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
        this.tlpEkipman.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpEkipman.Location = new System.Drawing.Point(10, 27);
        this.tlpEkipman.Name = "tlpEkipman";
        this.tlpEkipman.RowCount = 1;
        this.tlpEkipman.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpEkipman.Size = new System.Drawing.Size(416, 217);
        this.tlpEkipman.TabIndex = 0;

        this.pnlOzet.BackColor = System.Drawing.Color.White;
        this.pnlOzet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlOzet.Controls.Add(this.flpButonlar);
        this.pnlOzet.Controls.Add(this.lblOzet);
        this.pnlOzet.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlOzet.Location = new System.Drawing.Point(0, 386);
        this.pnlOzet.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
        this.pnlOzet.Name = "pnlOzet";
        this.pnlOzet.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
        this.pnlOzet.Size = new System.Drawing.Size(442, 107);
        this.pnlOzet.TabIndex = 2;

        this.flpButonlar.Controls.Add(this.btnKaydet);
        this.flpButonlar.Controls.Add(this.btnIptal);
        this.flpButonlar.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.flpButonlar.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpButonlar.Location = new System.Drawing.Point(14, 53);
        this.flpButonlar.Name = "flpButonlar";
        this.flpButonlar.Size = new System.Drawing.Size(412, 42);
        this.flpButonlar.TabIndex = 0;

        this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(30, 64, 175);
        this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnKaydet.FlatAppearance.BorderSize = 0;
        this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnKaydet.ForeColor = System.Drawing.Color.White;
        this.btnKaydet.Location = new System.Drawing.Point(234, 3);
        this.btnKaydet.Name = "btnKaydet";
        this.btnKaydet.Size = new System.Drawing.Size(175, 36);
        this.btnKaydet.TabIndex = 0;
        this.btnKaydet.Text = "Değişiklikleri Kaydet";
        this.btnKaydet.UseVisualStyleBackColor = false;
        this.btnKaydet.Click += new System.EventHandler(this.BtnKaydet_Click);

        this.btnIptal.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnIptal.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnIptal.FlatAppearance.BorderSize = 0;
        this.btnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnIptal.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
        this.btnIptal.Location = new System.Drawing.Point(132, 3);
        this.btnIptal.Name = "btnIptal";
        this.btnIptal.Size = new System.Drawing.Size(96, 36);
        this.btnIptal.TabIndex = 1;
        this.btnIptal.Text = "Vazgeç";
        this.btnIptal.UseVisualStyleBackColor = false;

        this.lblOzet.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblOzet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblOzet.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblOzet.Location = new System.Drawing.Point(14, 10);
        this.lblOzet.Name = "lblOzet";
        this.lblOzet.Size = new System.Drawing.Size(412, 46);
        this.lblOzet.TabIndex = 1;
        this.lblOzet.Text = "Saha ve saat dilimi seçiniz.";

        this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        this.ClientSize = new System.Drawing.Size(904, 581);
        this.Controls.Add(this.tlpAna);
        this.Controls.Add(this.pnlHeader);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.MinimumSize = new System.Drawing.Size(860, 560);
        this.Name = "FrmRezervasyonGuncelle";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Rezervasyon Güncelle";
        this.Load += new System.EventHandler(this.FrmRezervasyonGuncelle_Load);
        this.pnlHeader.ResumeLayout(false);
        this.tlpAna.ResumeLayout(false);
        this.grpSlot.ResumeLayout(false);
        this.tlpSlot.ResumeLayout(false);
        this.tlpSag.ResumeLayout(false);
        this.grpMusteri.ResumeLayout(false);
        this.tlpMusteri.ResumeLayout(false);
        this.tlpMusteri.PerformLayout();
        this.grpEkipman.ResumeLayout(false);
        this.pnlOzet.ResumeLayout(false);
        this.flpButonlar.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
