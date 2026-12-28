using HaliSaha.BLL;
using HaliSaha.Entities.Entities;
using HaliSaha.Entities.Models;
using HaliSaha.Entities.Policies;

namespace HaliSaha.UI.Forms;

public partial class FrmRezervasyonGuncelle : Form
{
    private readonly Rezervasyon? _mevcutRezervasyon;
    private readonly TesisServisi? _tesisServisi;
    private readonly MusteriServisi? _musteriServisi;
    private readonly EkipmanServisi? _ekipmanServisi;
    private readonly RezervasyonServisi? _rezervasyonServisi;

    private readonly List<EkipmanSatirKontrolu> _ekipmanSatirlari = new();
    private readonly List<EkipmanStokDurumu> _guncelStoklar = new();
    private bool _ilkYukleme = true;

    public FrmRezervasyonGuncelle()
    {
        InitializeComponent();
    }

    public FrmRezervasyonGuncelle(
        Rezervasyon mevcutRezervasyon,
        TesisServisi tesisServisi,
        MusteriServisi musteriServisi,
        EkipmanServisi ekipmanServisi,
        RezervasyonServisi rezervasyonServisi) : this()
    {
        _mevcutRezervasyon = mevcutRezervasyon;
        _tesisServisi = tesisServisi;
        _musteriServisi = musteriServisi;
        _ekipmanServisi = ekipmanServisi;
        _rezervasyonServisi = rezervasyonServisi;

        Text = $"Rezervasyon Güncelle (#{mevcutRezervasyon.Id})";
        lblHeader.Text = $"Rezervasyon Güncelleme  •  #{mevcutRezervasyon.Id} ({Rezervasyon.DurumMetniGetir(mevcutRezervasyon.Durum)})";
    }

    private void FrmRezervasyonGuncelle_Load(object? sender, EventArgs e)
    {
        if (DesignMode || _mevcutRezervasyon == null || _tesisServisi == null || _musteriServisi == null || _ekipmanServisi == null || _rezervasyonServisi == null)
        {
            return;
        }

        try
        {
            List<Tesis> tesisler = _tesisServisi.TumTesisleriGetir();
            cmbTesis.DataSource = tesisler;
            cmbTesis.DisplayMember = nameof(Tesis.Ad);
            cmbTesis.ValueMember = nameof(Tesis.Id);
            cmbTesis.SelectedValue = _mevcutRezervasyon.TesisId;

            List<Musteri> musteriler = _musteriServisi.MusterileriGetir();
            bool musteriListedeVar = false;
            foreach (Musteri m in musteriler)
            {
                if (m.Id == _mevcutRezervasyon.MusteriId)
                {
                    musteriListedeVar = true;
                    break;
                }
            }

            if (!musteriListedeVar)
            {
                Musteri? mevcutMusteri = _musteriServisi.MusteriGetir(_mevcutRezervasyon.MusteriId);
                if (mevcutMusteri != null)
                {
                    musteriler.Insert(0, mevcutMusteri);
                }
            }

            cmbMusteri.DataSource = musteriler;
            cmbMusteri.DisplayMember = nameof(Musteri.AdSoyad);
            cmbMusteri.ValueMember = nameof(Musteri.Id);
            cmbMusteri.SelectedValue = _mevcutRezervasyon.MusteriId;

            dtpTarih.Value = _mevcutRezervasyon.BaslangicZamani.Date;
            txtNotlar.Text = _mevcutRezervasyon.Notlar != null ? _mevcutRezervasyon.Notlar : string.Empty;

            EkipmanSatirlariniOlustur();
            SahalariYukle(_mevcutRezervasyon.SahaId);
            SaatleriYukle(_mevcutRezervasyon.BaslangicZamani);

            foreach (RezervasyonEkipman item in _mevcutRezervasyon.Ekipmanlar)
            {
                foreach (EkipmanSatirKontrolu satir in _ekipmanSatirlari)
                {
                    if (satir.EkipmanTuruId == item.EkipmanTuruId)
                    {
                        decimal deger = item.Adet <= satir.SayiKutusu.Maximum
                            ? item.Adet
                            : satir.SayiKutusu.Maximum;
                        satir.SayiKutusu.Value = deger;
                        break;
                    }
                }
            }

            _ilkYukleme = false;
            EkipmanStoklariniGuncelle();
            UcretOzetiniGuncelle();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Rezervasyon verileri yüklenemedi:\n\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    private void CmbTesis_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_ilkYukleme && !DesignMode)
        {
            SahalariYukle(null);
        }
    }

    private void CmbSaha_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_ilkYukleme && !DesignMode)
        {
            SaatleriYukle(null);
        }
    }

    private void DtpTarih_ValueChanged(object? sender, EventArgs e)
    {
        if (!_ilkYukleme && !DesignMode)
        {
            SaatleriYukle(null);
        }
    }

    private void LstSaatler_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (DesignMode || _ekipmanServisi == null || _rezervasyonServisi == null)
        {
            return;
        }

        EkipmanStoklariniGuncelle();
        UcretOzetiniGuncelle();
    }

    private void NudEkipman_ValueChanged(object? sender, EventArgs e)
    {
        if (DesignMode)
        {
            return;
        }

        StokRenkleriniGuncelle();
        UcretOzetiniGuncelle();
    }

    private void EkipmanSatirlariniOlustur()
    {
        if (_ekipmanServisi == null)
        {
            return;
        }

        tlpEkipman.Controls.Clear();
        tlpEkipman.RowStyles.Clear();
        _ekipmanSatirlari.Clear();

        List<EkipmanTuru> turler = _ekipmanServisi.TumEkipmanTurleriniGetir();
        List<EkipmanTuru> secilebilirTurler = new();

        foreach (EkipmanTuru tur in turler)
        {
            if (tur.PolitikaGetir().KullaniciSecilebilirMi)
            {
                secilebilirTurler.Add(tur);
            }
        }

        tlpEkipman.RowCount = secilebilirTurler.Count > 0 ? secilebilirTurler.Count : 1;

        for (int i = 0; i < secilebilirTurler.Count; i++)
        {
            EkipmanTuru tur = secilebilirTurler[i];
            EkipmanPolitikasi politika = tur.PolitikaGetir();
            tlpEkipman.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            Label lblAd = new()
            {
                Text = $"{tur.Ad}\n{politika.BirimKiraUcreti:N2} ₺ / adet",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            Label lblStok = new()
            {
                Text = politika.YenilenmeSuresiSaat > 0
                    ? $"Kalan: - / {politika.SahaBasinaMaxAdet}\n{politika.YenilenmeSuresiSaat} saatte yenilenir"
                    : $"Kalan: - / {politika.SahaBasinaMaxAdet}\nMaç süresince meşgul",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 8.5F)
            };

            NumericUpDown nud = new()
            {
                Minimum = 0,
                Maximum = 50,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 11, 4, 11),
                TextAlign = HorizontalAlignment.Center
            };
            nud.ValueChanged += NudEkipman_ValueChanged;

            tlpEkipman.Controls.Add(lblAd, 0, i);
            tlpEkipman.Controls.Add(lblStok, 1, i);
            tlpEkipman.Controls.Add(nud, 2, i);

            _ekipmanSatirlari.Add(new EkipmanSatirKontrolu(tur.Id, nud, lblStok));
        }
    }

    private void SahalariYukle(int? seciliSahaId)
    {
        if (_tesisServisi == null || cmbTesis.SelectedItem is not Tesis tesis)
        {
            return;
        }

        List<Saha> sahalar = _tesisServisi.TesiseGoreSahalariGetir(tesis.Id);
        cmbSaha.DataSource = sahalar;
        cmbSaha.DisplayMember = nameof(Saha.SahaAdi);
        cmbSaha.ValueMember = nameof(Saha.Id);

        if (seciliSahaId.HasValue)
        {
            foreach (Saha s in sahalar)
            {
                if (s.Id == seciliSahaId.Value)
                {
                    cmbSaha.SelectedValue = seciliSahaId.Value;
                    break;
                }
            }
        }

        SaatleriYukle(null);
    }

    private void SaatleriYukle(DateTime? seciliBaslangic)
    {
        if (_rezervasyonServisi == null || _mevcutRezervasyon == null || cmbSaha.SelectedItem is not Saha saha)
        {
            return;
        }

        List<SaatDilimiDurumu> dilimler = _rezervasyonServisi.GunlukSaatDilimleriniGetir(
            saha.Id,
            dtpTarih.Value.Date,
            _mevcutRezervasyon.Id);

        lstSaatler.DataSource = dilimler;

        int secilecekIndex = -1;
        if (seciliBaslangic.HasValue)
        {
            for (int i = 0; i < dilimler.Count; i++)
            {
                if (dilimler[i].Baslangic == seciliBaslangic.Value)
                {
                    secilecekIndex = i;
                    break;
                }
            }
        }

        if (secilecekIndex < 0)
        {
            for (int i = 0; i < dilimler.Count; i++)
            {
                if (dilimler[i].MusaitMi)
                {
                    secilecekIndex = i;
                    break;
                }
            }
        }

        if (secilecekIndex >= 0)
        {
            lstSaatler.SelectedIndex = secilecekIndex;
        }

        EkipmanStoklariniGuncelle();
        UcretOzetiniGuncelle();
    }

    private void EkipmanStoklariniGuncelle()
    {
        if (_ekipmanServisi == null || _mevcutRezervasyon == null || cmbSaha.SelectedItem is not Saha saha || lstSaatler.SelectedItem is not SaatDilimiDurumu dilim)
        {
            return;
        }

        List<EkipmanStokDurumu> stoklar = _ekipmanServisi.KalanStoklariHesapla(
            saha.Id,
            dilim.Baslangic,
            dilim.Bitis,
            _mevcutRezervasyon.Id);

        _guncelStoklar.Clear();
        foreach (EkipmanStokDurumu stok in stoklar)
        {
            _guncelStoklar.Add(stok);
            foreach (EkipmanSatirKontrolu satir in _ekipmanSatirlari)
            {
                if (satir.EkipmanTuruId == stok.EkipmanTuruId)
                {
                    string yenilenmeMetni = stok.YenilenmeSuresiSaat > 0
                        ? $"{stok.YenilenmeSuresiSaat} saatte yenilenir"
                        : "Maç bitince boşa çıkar";
                    satir.StokEtiketi.Text = $"Kalan: {stok.KalanStok} / {stok.MaxAdet}\n{yenilenmeMetni}";
                    break;
                }
            }
        }

        StokRenkleriniGuncelle();
    }

    private void StokRenkleriniGuncelle()
    {
        foreach (EkipmanSatirKontrolu satir in _ekipmanSatirlari)
        {
            EkipmanStokDurumu? stok = StokBul(satir.EkipmanTuruId);
            if (stok == null)
            {
                continue;
            }

            bool yetersiz = satir.SayiKutusu.Value > stok.KalanStok;
            satir.StokEtiketi.ForeColor = yetersiz
                ? Color.FromArgb(185, 28, 28)
                : stok.KalanStok == 0
                    ? Color.FromArgb(154, 52, 18)
                    : Color.FromArgb(22, 101, 52);
        }
    }

    private EkipmanStokDurumu? StokBul(int ekipmanTuruId)
    {
        foreach (EkipmanStokDurumu stok in _guncelStoklar)
        {
            if (stok.EkipmanTuruId == ekipmanTuruId)
            {
                return stok;
            }
        }

        return null;
    }

    private List<EkipmanSecimi> SeciliEkipmanlariGetir()
    {
        List<EkipmanSecimi> secimler = new();
        foreach (EkipmanSatirKontrolu satir in _ekipmanSatirlari)
        {
            secimler.Add(new EkipmanSecimi
            {
                EkipmanTuruId = satir.EkipmanTuruId,
                Adet = (int)satir.SayiKutusu.Value
            });
        }

        return secimler;
    }

    private void UcretOzetiniGuncelle()
    {
        if (_rezervasyonServisi == null || cmbSaha.SelectedItem is not Saha saha || lstSaatler.SelectedItem is not SaatDilimiDurumu dilim)
        {
            lblOzet.Text = "Saha ve saat dilimi seçiniz.";
            return;
        }

        List<EkipmanSecimi> secimler = SeciliEkipmanlariGetir();
        UcretOzeti ozet = _rezervasyonServisi.UcretHesapla(saha.Id, dilim.Baslangic, dilim.Bitis, secimler);
        lblOzet.Text = $"{ozet.TarifeAdi}\nSaha: {ozet.SahaUcreti:N2} ₺   +   Ekipman: {ozet.EkipmanUcreti:N2} ₺   =   Toplam: {ozet.ToplamTutar:N2} ₺";
    }

    private void LstSaatler_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= lstSaatler.Items.Count)
        {
            return;
        }

        if (lstSaatler.Items[e.Index] is not SaatDilimiDurumu dilim)
        {
            return;
        }

        bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Color arkaPlan = secili
            ? Color.FromArgb(30, 64, 175)
            : dilim.MusaitMi
                ? Color.FromArgb(240, 253, 244)
                : dilim.DurumMetni == "GEÇMİŞ"
                    ? Color.FromArgb(241, 245, 249)
                    : Color.FromArgb(254, 242, 242);

        Color yaziRengi = secili
            ? Color.White
            : dilim.MusaitMi
                ? Color.FromArgb(22, 101, 52)
                : dilim.DurumMetni == "GEÇMİŞ"
                    ? Color.FromArgb(100, 116, 139)
                    : Color.FromArgb(185, 28, 28);

        using SolidBrush bgBrush = new(arkaPlan);
        e.Graphics.FillRectangle(bgBrush, e.Bounds);
        TextRenderer.DrawText(
            e.Graphics,
            dilim.GorunumMetni,
            e.Font != null ? e.Font : Font,
            new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height),
            yaziRengi,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        if (DesignMode || _rezervasyonServisi == null || _mevcutRezervasyon == null)
        {
            return;
        }

        try
        {
            if (cmbSaha.SelectedItem is not Saha saha)
            {
                MessageBox.Show("Lütfen bir saha seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbMusteri.SelectedItem is not Musteri musteri)
            {
                MessageBox.Show("Lütfen bir müşteri seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lstSaatler.SelectedItem is not SaatDilimiDurumu dilim)
            {
                MessageBox.Show("Lütfen bir saat dilimi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RezervasyonIstegi istek = new()
            {
                RezervasyonId = _mevcutRezervasyon.Id,
                SahaId = saha.Id,
                MusteriId = musteri.Id,
                BaslangicZamani = dilim.Baslangic,
                BitisZamani = dilim.Bitis,
                Notlar = txtNotlar.Text,
                EkipmanAdetleri = SeciliEkipmanlariGetir()
            };

            _rezervasyonServisi.RezervasyonGuncelle(istek);
            MessageBox.Show("Rezervasyon başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Güncelleme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private class EkipmanSatirKontrolu
    {
        public int EkipmanTuruId { get; }
        public NumericUpDown SayiKutusu { get; }
        public Label StokEtiketi { get; }

        public EkipmanSatirKontrolu(int ekipmanTuruId, NumericUpDown sayiKutusu, Label stokEtiketi)
        {
            EkipmanTuruId = ekipmanTuruId;
            SayiKutusu = sayiKutusu;
            StokEtiketi = stokEtiketi;
        }
    }
}
