using HaliSaha.BLL;
using HaliSaha.Entities.Entities;

namespace HaliSaha.UI.Forms;

public partial class FrmTesisSecim : Form
{
    private readonly TesisServisi? _tesisServisi;
    private readonly MusteriServisi? _musteriServisi;
    private readonly EkipmanServisi? _ekipmanServisi;
    private readonly RezervasyonServisi? _rezervasyonServisi;

    public FrmTesisSecim()
    {
        InitializeComponent();
    }

    public FrmTesisSecim(
        TesisServisi tesisServisi,
        MusteriServisi musteriServisi,
        EkipmanServisi ekipmanServisi,
        RezervasyonServisi rezervasyonServisi) : this()
    {
        _tesisServisi = tesisServisi;
        _musteriServisi = musteriServisi;
        _ekipmanServisi = ekipmanServisi;
        _rezervasyonServisi = rezervasyonServisi;
    }

    private void FrmTesisSecim_Load(object? sender, EventArgs e)
    {
        if (DesignMode || _tesisServisi == null)
        {
            return;
        }

        TesisleriYukle();
    }

    private void TesisleriYukle()
    {
        if (_tesisServisi == null)
        {
            return;
        }

        try
        {
            List<Tesis> tesisler = _tesisServisi.TumTesisleriGetir();
            tlpKartlar.Controls.Clear();
            tlpKartlar.ColumnStyles.Clear();

            Color[] vurguRenkleri =
            {
                Color.FromArgb(21, 128, 61),
                Color.FromArgb(3, 105, 161),
                Color.FromArgb(124, 58, 237)
            };

            if (tesisler.Count == 1)
            {
                tlpKartlar.ColumnCount = 3;
                tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
                tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
                tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));

                Panel kart = TesisKartiOlustur(tesisler[0], vurguRenkleri[0]);
                tlpKartlar.Controls.Add(kart, 1, 0);
            }
            else
            {
                int kolonSayisi = tesisler.Count > 1 ? tesisler.Count : 1;
                tlpKartlar.ColumnCount = kolonSayisi;

                for (int i = 0; i < kolonSayisi; i++)
                {
                    tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / kolonSayisi));
                }

                for (int i = 0; i < tesisler.Count; i++)
                {
                    Tesis tesis = tesisler[i];
                    Color vurgu = vurguRenkleri[i % vurguRenkleri.Length];
                    Panel kart = TesisKartiOlustur(tesis, vurgu);
                    tlpKartlar.Controls.Add(kart, i, 0);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Tesis bilgileri yüklenirken hata oluştu:\n\n{ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private Panel TesisKartiOlustur(Tesis tesis, Color vurguRengi)
    {
        Panel disKart = new()
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(12),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(0)
        };

        Panel ustSerit = new()
        {
            Dock = DockStyle.Top,
            Height = 10,
            BackColor = vurguRengi
        };

        Panel icAlan = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(22, 18, 22, 18)
        };

        bool bucukluVar = false;
        foreach (Saha s in tesis.Sahalar)
        {
            if (s.BucukluSaatDestekli)
            {
                bucukluVar = true;
                break;
            }
        }

        string rozetMetni = bucukluVar
            ? $"{tesis.Sahalar.Count} Saha  •  Saha 2 Sadece Buçuklu Saatler"
            : $"{tesis.Sahalar.Count} Saha  •  Tam Saatler";

        Label lblAd = new()
        {
            Text = tesis.Ad,
            ForeColor = Color.FromArgb(15, 23, 42),
            Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 40
        };

        Label lblRozet = new()
        {
            Text = rozetMetni,
            ForeColor = vurguRengi,
            BackColor = Color.FromArgb(241, 245, 249),
            Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 32,
            TextAlign = ContentAlignment.MiddleCenter
        };

        List<string> sahaSatirlari = new();
        foreach (Saha s in tesis.Sahalar)
        {
            if (s.BucukluSaatDestekli)
            {
                sahaSatirlari.Add($"• {s.SahaAdi}: Sadece Buçuklu Saatler ({s.GunduzSaatlikUcret:N0} ₺ / saat)");
            }
            else
            {
                sahaSatirlari.Add($"• {s.SahaAdi}: Tam Saatler ({s.GunduzSaatlikUcret:N0} ₺ / saat)");
            }
        }

        string sahaListesiMetni = string.Join(Environment.NewLine, sahaSatirlari.ToArray());

        Label lblBilgi = new()
        {
            Text = $"Çalışma Saatleri: {tesis.AcilisSaati:hh\\:mm} - {(tesis.KapanisSaati == TimeSpan.Zero ? "00:00" : tesis.KapanisSaati.ToString(@"hh\:mm"))}\n" +
                   $"Telefon: {tesis.Telefon}\n" +
                   $"Adres: {tesis.Adres}\n\n" +
                   $"Sahalar (Sabit Saatlik Ücret):\n{sahaListesiMetni}",
            ForeColor = Color.FromArgb(71, 85, 105),
            Font = new Font("Segoe UI", 9.3F),
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 14, 0, 12)
        };

        Button btnSec = new()
        {
            Text = "Tesisi Seç ve Devam Et",
            Dock = DockStyle.Bottom,
            Height = 44,
            BackColor = vurguRengi,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Tag = tesis
        };
        btnSec.FlatAppearance.BorderSize = 0;
        btnSec.Click += BtnTesisSec_Click;

        icAlan.Controls.Add(lblBilgi);
        icAlan.Controls.Add(lblRozet);
        icAlan.Controls.Add(lblAd);
        icAlan.Controls.Add(btnSec);

        disKart.Controls.Add(icAlan);
        disKart.Controls.Add(ustSerit);

        return disKart;
    }

    private void BtnTesisSec_Click(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.Tag is Tesis tesis)
        {
            TesisAc(tesis);
        }
    }

    private void TesisAc(Tesis tesis)
    {
        if (_tesisServisi == null || _musteriServisi == null || _ekipmanServisi == null || _rezervasyonServisi == null)
        {
            return;
        }

        FrmAnaPanel anaPanel = new(
            tesis,
            _tesisServisi,
            _musteriServisi,
            _ekipmanServisi,
            _rezervasyonServisi);

        Hide();
        DialogResult sonuc = anaPanel.ShowDialog(this);
        if (sonuc == DialogResult.Retry)
        {
            TesisleriYukle();
            Show();
        }
        else
        {
            Close();
        }
    }
}
