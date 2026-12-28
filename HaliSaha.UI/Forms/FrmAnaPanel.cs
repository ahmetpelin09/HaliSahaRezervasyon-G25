using HaliSaha.BLL;
using HaliSaha.Entities.Entities;
using HaliSaha.Entities.Enums;
using HaliSaha.Entities.Models;
using HaliSaha.Entities.Policies;

namespace HaliSaha.UI.Forms;

public partial class FrmAnaPanel : Form
{
    private readonly Tesis? _aktifTesis;
    private readonly TesisServisi? _tesisServisi;
    private readonly MusteriServisi? _musteriServisi;
    private readonly EkipmanServisi? _ekipmanServisi;
    private readonly RezervasyonServisi? _rezervasyonServisi;

    private readonly List<EkipmanSatirKontrolu> _ekipmanSatirlari = new();
    private readonly List<EkipmanStokDurumu> _guncelStoklar = new();
    private List<Rezervasyon> _listelenenRezervasyonlar = new();
    private int? _seciliMusteriId;
    private bool _yuklemeTamamlandi;

    public FrmAnaPanel()
    {
        InitializeComponent();
    }

    public FrmAnaPanel(
        Tesis aktifTesis,
        TesisServisi tesisServisi,
        MusteriServisi musteriServisi,
        EkipmanServisi ekipmanServisi,
        RezervasyonServisi rezervasyonServisi) : this()
    {
        _aktifTesis = aktifTesis;
        _tesisServisi = tesisServisi;
        _musteriServisi = musteriServisi;
        _ekipmanServisi = ekipmanServisi;
        _rezervasyonServisi = rezervasyonServisi;

        Text = $"Halı Saha Rezervasyon Sistemi - {aktifTesis.Ad}";
        lblTesisBaslik.Text = aktifTesis.Ad;

        string kapanisMetni = aktifTesis.KapanisSaati == TimeSpan.Zero
            ? "00:00"
            : aktifTesis.KapanisSaati.ToString(@"hh\:mm");
        lblTesisAlt.Text = $"{aktifTesis.Sahalar.Count} Saha  •  Çalışma Saatleri: {aktifTesis.AcilisSaati:hh\\:mm} - {kapanisMetni}  •  {aktifTesis.Telefon}";
    }

    private void FrmAnaPanel_Load(object? sender, EventArgs e)
    {
        if (DesignMode || _aktifTesis == null || _tesisServisi == null || _musteriServisi == null || _ekipmanServisi == null || _rezervasyonServisi == null)
        {
            return;
        }

        try
        {
            dtpRezTarih.Value = DateTime.Today;
            dtpFiltreBaslangic.Value = DateTime.Today.AddDays(-7);
            dtpFiltreBitis.Value = DateTime.Today.AddDays(30);
            cmbFiltreDurum.SelectedIndex = 0;

            List<Saha> aktifSahalar = _tesisServisi.TesiseGoreSahalariGetir(_aktifTesis.Id);
            cmbRezSaha.DataSource = aktifSahalar;
            cmbRezSaha.DisplayMember = nameof(Saha.SahaAdi);
            cmbRezSaha.ValueMember = nameof(Saha.Id);

            EkipmanSatirlariniOlustur();

            List<Tesis> filtreTesisler = new()
            {
                new Tesis { Id = 0, Ad = "Tüm Tesisler" }
            };
            foreach (Tesis tesis in _tesisServisi.TumTesisleriGetir())
            {
                filtreTesisler.Add(tesis);
            }
            cmbFiltreTesis.DataSource = filtreTesisler;
            cmbFiltreTesis.DisplayMember = nameof(Tesis.Ad);
            cmbFiltreTesis.ValueMember = nameof(Tesis.Id);
            cmbFiltreTesis.SelectedValue = _aktifTesis.Id;

            RezervasyonKolonlariniHazirla();
            EkipmanKolonlariniHazirla();
            MusteriKolonlariniHazirla();

            _yuklemeTamamlandi = true;

            SaatDilimleriniYenile();
            FiltreSahalariniYukle();
            RezervasyonlariYukle();
            MusteriGridiniYukle();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ekran verileri yüklenirken hata oluştu:\n\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnTesisDegistir_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Retry;
        Close();
    }

    private void CmbRezSaha_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_yuklemeTamamlandi && !DesignMode)
        {
            SaatDilimleriniYenile();
        }
    }

    private void DtpRezTarih_ValueChanged(object? sender, EventArgs e)
    {
        if (_yuklemeTamamlandi && !DesignMode)
        {
            SaatDilimleriniYenile();
        }
    }

    private void LstSaatler_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (DesignMode || !_yuklemeTamamlandi)
        {
            return;
        }

        CanliEkipmanStoklariniYenile();
        UcretOzetiniYenile();
    }

    private void CmbFiltreTesis_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_yuklemeTamamlandi && !DesignMode)
        {
            FiltreSahalariniYukle();
        }
    }

    private void ChkTarihFiltre_CheckedChanged(object? sender, EventArgs e)
    {
        dtpFiltreBaslangic.Enabled = chkTarihFiltre.Checked;
        dtpFiltreBitis.Enabled = chkTarihFiltre.Checked;
    }

    private void BtnFiltrele_Click(object? sender, EventArgs e)
    {
        if (!DesignMode)
        {
            RezervasyonlariYukle();
        }
    }

    private void BtnFiltreTemizle_Click(object? sender, EventArgs e)
    {
        if (!DesignMode)
        {
            FiltreleriTemizle();
        }
    }

    private void BtnOnayla_Click(object? sender, EventArgs e)
    {
        DurumIslemiUygula(RezervasyonDurumu.Onaylandi);
    }

    private void BtnTamamla_Click(object? sender, EventArgs e)
    {
        DurumIslemiUygula(RezervasyonDurumu.Tamamlandi);
    }

    private void BtnIptalEt_Click(object? sender, EventArgs e)
    {
        DurumIslemiUygula(RezervasyonDurumu.IptalEdildi);
    }

    private void BtnMusteriAra_Click(object? sender, EventArgs e)
    {
        if (!DesignMode)
        {
            MusteriGridiniYukle();
        }
    }

    private void BtnMusteriTemizle_Click(object? sender, EventArgs e)
    {
        MusteriFormunuTemizle();
    }

    private void NudEkipman_ValueChanged(object? sender, EventArgs e)
    {
        if (DesignMode)
        {
            return;
        }

        EkipmanRenkleriniGuncelle();
        UcretOzetiniYenile();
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
            tlpEkipman.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));

            Label lblAd = new()
            {
                Text = $"{tur.Ad}\nBirim: {politika.BirimKiraUcreti:N2} ₺",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };

            string kuralBilgi = politika.YenilenmeSuresiSaat > 0
                ? $"{politika.YenilenmeSuresiSaat} saatte yenilenir"
                : "Maç süresince meşgul";

            Label lblStok = new()
            {
                Text = $"Kalan: - / {politika.SahaBasinaMaxAdet}\n{kuralBilgi}",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(71, 85, 105)
            };

            NumericUpDown nud = new()
            {
                Minimum = 0,
                Maximum = 50,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 12, 4, 12),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Center
            };
            nud.ValueChanged += NudEkipman_ValueChanged;

            tlpEkipman.Controls.Add(lblAd, 0, i);
            tlpEkipman.Controls.Add(lblStok, 1, i);
            tlpEkipman.Controls.Add(nud, 2, i);

            _ekipmanSatirlari.Add(new EkipmanSatirKontrolu(tur.Id, nud, lblStok));
        }
    }

    private void SaatDilimleriniYenile()
    {
        if (_rezervasyonServisi == null || cmbRezSaha.SelectedItem is not Saha saha)
        {
            return;
        }

        lblPolitikaBilgi.Text = saha.BucukluSaatDestekli
            ? "Saat Politikası: Sadece Buçuklu Saatler (Örn: 17:30-18:30, 22:30-23:30)"
            : "Saat Politikası: Sadece Tam Saatler (Örn: 17:00-18:00, 22:00-23:00)";
        lblPolitikaBilgi.ForeColor = saha.BucukluSaatDestekli
            ? Color.FromArgb(124, 58, 237)
            : Color.FromArgb(21, 128, 61);

        SaatDilimiDurumu? oncekiDilim = lstSaatler.SelectedItem as SaatDilimiDurumu;
        DateTime? oncekiBaslangic = oncekiDilim != null ? oncekiDilim.Baslangic : null;
        List<SaatDilimiDurumu> dilimler = _rezervasyonServisi.GunlukSaatDilimleriniGetir(
            saha.Id,
            dtpRezTarih.Value.Date);

        lstSaatler.DataSource = dilimler;

        int secilecek = -1;
        if (oncekiBaslangic.HasValue)
        {
            for (int i = 0; i < dilimler.Count; i++)
            {
                if (dilimler[i].Baslangic == oncekiBaslangic.Value)
                {
                    secilecek = i;
                    break;
                }
            }
        }

        if (secilecek < 0)
        {
            for (int i = 0; i < dilimler.Count; i++)
            {
                if (dilimler[i].MusaitMi)
                {
                    secilecek = i;
                    break;
                }
            }
        }

        if (secilecek >= 0)
        {
            lstSaatler.SelectedIndex = secilecek;
        }

        CanliEkipmanStoklariniYenile();
        UcretOzetiniYenile();
    }

    private void CanliEkipmanStoklariniYenile()
    {
        if (_ekipmanServisi == null || cmbRezSaha.SelectedItem is not Saha saha || lstSaatler.SelectedItem is not SaatDilimiDurumu dilim)
        {
            return;
        }

        List<EkipmanStokDurumu> stoklar = _ekipmanServisi.KalanStoklariHesapla(
            saha.Id,
            dilim.Baslangic,
            dilim.Bitis);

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

        EkipmanRenkleriniGuncelle();
    }

    private void EkipmanRenkleriniGuncelle()
    {
        foreach (EkipmanSatirKontrolu satir in _ekipmanSatirlari)
        {
            EkipmanStokDurumu? stok = StokBul(satir.EkipmanTuruId);
            if (stok == null)
            {
                continue;
            }

            satir.StokEtiketi.ForeColor = satir.SayiKutusu.Value > stok.KalanStok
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

    private void UcretOzetiniYenile()
    {
        if (_rezervasyonServisi == null || cmbRezSaha.SelectedItem is not Saha saha || lstSaatler.SelectedItem is not SaatDilimiDurumu dilim)
        {
            lblTarifeBilgi.Text = "Tarife: -";
            lblSahaUcreti.Text = "Saha Ücreti: 0,00 ₺";
            lblEkipmanUcreti.Text = "Ekipman Ücreti: 0,00 ₺";
            lblToplamTutar.Text = "Toplam Tutar: 0,00 ₺";
            return;
        }

        List<EkipmanSecimi> secimler = SeciliEkipmanlariGetir();
        UcretOzeti ozet = _rezervasyonServisi.UcretHesapla(saha.Id, dilim.Baslangic, dilim.Bitis, secimler);

        lblTarifeBilgi.Text = $"{ozet.TarifeAdi}  •  {dilim.SaatAraligi}";
        lblSahaUcreti.Text = $"Saha Ücreti: {ozet.SahaUcreti:N2} ₺";
        lblEkipmanUcreti.Text = $"Ekipman Ücreti: {ozet.EkipmanUcreti:N2} ₺";
        lblToplamTutar.Text = $"Toplam Tutar: {ozet.ToplamTutar:N2} ₺";
    }

    private void BtnRezervasyonOlustur_Click(object? sender, EventArgs e)
    {
        if (DesignMode || _rezervasyonServisi == null)
        {
            return;
        }

        try
        {
            if (cmbRezSaha.SelectedItem is not Saha saha)
            {
                MessageBox.Show("Lütfen bir saha seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lstSaatler.SelectedItem is not SaatDilimiDurumu dilim)
            {
                MessageBox.Show("Lütfen bir saat dilimi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RezervasyonIstegi istek = new()
            {
                SahaId = saha.Id,
                MusteriAdSoyad = txtRezMusteriAdSoyad.Text,
                MusteriTelefon = txtRezMusteriTelefon.Text,
                MusteriEposta = txtRezMusteriEposta.Text,
                BaslangicZamani = dilim.Baslangic,
                BitisZamani = dilim.Bitis,
                Notlar = txtRezNotlar.Text,
                EkipmanAdetleri = SeciliEkipmanlariGetir()
            };

            Rezervasyon olusan = _rezervasyonServisi.RezervasyonOlustur(istek);

            txtRezMusteriAdSoyad.Clear();
            txtRezMusteriTelefon.Clear();
            txtRezMusteriEposta.Clear();
            txtRezNotlar.Clear();
            foreach (EkipmanSatirKontrolu satir in _ekipmanSatirlari)
            {
                satir.SayiKutusu.Value = 0;
            }

            SaatDilimleriniYenile();
            RezervasyonlariYukle();
            MusteriGridiniYukle();

            MessageBox.Show(
                $"Rezervasyon başarıyla oluşturuldu!\n\n" +
                $"Kayıt No: #{olusan.Id}\n" +
                $"Tesis / Saha: {olusan.TesisAdi} - {olusan.SahaAdi}\n" +
                $"Tarih / Saat: {olusan.BaslangicZamani:dd.MM.yyyy HH:mm} - {olusan.BitisZamani:HH:mm}\n" +
                $"Toplam Tutar: {olusan.ToplamTutar:N2} ₺\n" +
                $"Durum: {Rezervasyon.DurumMetniGetir(olusan.Durum)}",
                "Rezervasyon Kaydedildi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Rezervasyon Oluşturulamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void RezervasyonKolonlariniHazirla()
    {
        if (dgvRezervasyonlar.Columns.Count > 0)
        {
            return;
        }

        dgvRezervasyonlar.Columns.Add("Id", "No");
        dgvRezervasyonlar.Columns["Id"].FillWeight = 38;
        dgvRezervasyonlar.Columns.Add("Tesis", "Tesis");
        dgvRezervasyonlar.Columns.Add("Saha", "Saha");
        dgvRezervasyonlar.Columns["Saha"].FillWeight = 58;
        dgvRezervasyonlar.Columns.Add("Musteri", "Müşteri");
        dgvRezervasyonlar.Columns.Add("Telefon", "Telefon");
        dgvRezervasyonlar.Columns.Add("Baslangic", "Başlangıç");
        dgvRezervasyonlar.Columns.Add("Bitis", "Bitiş");
        dgvRezervasyonlar.Columns["Bitis"].FillWeight = 48;
        dgvRezervasyonlar.Columns.Add("Durum", "Durum");
        dgvRezervasyonlar.Columns.Add("SahaUcreti", "Saha Ücreti");
        dgvRezervasyonlar.Columns.Add("EkipmanUcreti", "Ekipman");
        dgvRezervasyonlar.Columns.Add("ToplamTutar", "Toplam");
    }

    private void EkipmanKolonlariniHazirla()
    {
        if (dgvRezEkipmanlari.Columns.Count > 0)
        {
            return;
        }

        dgvRezEkipmanlari.Columns.Add("Ekipman", "Ekipman");
        dgvRezEkipmanlari.Columns.Add("Adet", "Adet");
        dgvRezEkipmanlari.Columns.Add("BirimUcret", "Birim Ücret");
        dgvRezEkipmanlari.Columns.Add("AraToplam", "Ara Toplam");
    }

    private void MusteriKolonlariniHazirla()
    {
        if (dgvMusteriler.Columns.Count > 0)
        {
            return;
        }

        dgvMusteriler.Columns.Add("Id", "No");
        dgvMusteriler.Columns["Id"].FillWeight = 36;
        dgvMusteriler.Columns.Add("AdSoyad", "Ad Soyad");
        dgvMusteriler.Columns.Add("Telefon", "Telefon");
        dgvMusteriler.Columns.Add("Eposta", "E-posta");
        dgvMusteriler.Columns.Add("KayitTarihi", "Kayıt Tarihi");
    }

    private void FiltreSahalariniYukle()
    {
        if (_tesisServisi == null)
        {
            return;
        }

        List<Saha> sahalar = new() { new Saha { Id = 0, SahaAdi = "Tüm Sahalar" } };
        List<Saha> kaynakSahalar;
        if (cmbFiltreTesis.SelectedItem is Tesis tesis && tesis.Id > 0)
        {
            kaynakSahalar = _tesisServisi.TesiseGoreSahalariGetir(tesis.Id);
        }
        else
        {
            kaynakSahalar = _tesisServisi.TumSahalariGetir();
        }

        foreach (Saha s in kaynakSahalar)
        {
            sahalar.Add(s);
        }

        cmbFiltreSaha.DataSource = sahalar;
        cmbFiltreSaha.DisplayMember = nameof(Saha.SahaAdi);
        cmbFiltreSaha.ValueMember = nameof(Saha.Id);
    }

    private void FiltreleriTemizle()
    {
        if (_aktifTesis == null)
        {
            return;
        }

        cmbFiltreTesis.SelectedValue = _aktifTesis.Id;
        FiltreSahalariniYukle();
        chkTarihFiltre.Checked = false;
        cmbFiltreDurum.SelectedIndex = 0;
        txtFiltreArama.Clear();
        RezervasyonlariYukle();
    }

    private void RezervasyonlariYukle()
    {
        if (_rezervasyonServisi == null)
        {
            return;
        }

        try
        {
            RezervasyonDurumu? seciliDurum = null;
            switch (cmbFiltreDurum.SelectedIndex)
            {
                case 1:
                    seciliDurum = RezervasyonDurumu.Bekliyor;
                    break;
                case 2:
                    seciliDurum = RezervasyonDurumu.Onaylandi;
                    break;
                case 3:
                    seciliDurum = RezervasyonDurumu.Tamamlandi;
                    break;
                case 4:
                    seciliDurum = RezervasyonDurumu.IptalEdildi;
                    break;
                default:
                    seciliDurum = null;
                    break;
            }

            RezervasyonFiltre filtre = new()
            {
                TesisId = (cmbFiltreTesis.SelectedItem is Tesis t && t.Id > 0) ? t.Id : null,
                SahaId = (cmbFiltreSaha.SelectedItem is Saha s && s.Id > 0) ? s.Id : null,
                BaslangicTarihi = chkTarihFiltre.Checked ? dtpFiltreBaslangic.Value.Date : null,
                BitisTarihi = chkTarihFiltre.Checked ? dtpFiltreBitis.Value.Date : null,
                Durum = seciliDurum,
                AramaMetni = txtFiltreArama.Text
            };

            _listelenenRezervasyonlar = _rezervasyonServisi.RezervasyonlariFiltrele(filtre);
            RezervasyonKolonlariniHazirla();
            dgvRezervasyonlar.Rows.Clear();

            foreach (Rezervasyon r in _listelenenRezervasyonlar)
            {
                dgvRezervasyonlar.Rows.Add(
                    r.Id,
                    r.TesisAdi,
                    r.SahaAdi,
                    r.MusteriAdi,
                    r.MusteriTelefon,
                    r.BaslangicZamani.ToString("dd.MM.yyyy HH:mm"),
                    r.BitisZamani.ToString("HH:mm"),
                    Rezervasyon.DurumMetniGetir(r.Durum),
                    $"{r.SahaUcreti:N2} ₺",
                    $"{r.EkipmanUcreti:N2} ₺",
                    $"{r.ToplamTutar:N2} ₺");
            }

            if (_listelenenRezervasyonlar.Count == 0)
            {
                lblSeciliRezDetay.Text = "Filtreye uygun rezervasyon bulunamadı.";
                dgvRezEkipmanlari.Rows.Clear();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Rezervasyonlar listelenirken hata oluştu:\n\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private Rezervasyon? SeciliRezervasyonGetir()
    {
        if (dgvRezervasyonlar.CurrentRow == null)
        {
            return null;
        }

        object? idVal = dgvRezervasyonlar.CurrentRow.Cells["Id"].Value;
        if (idVal == null || !int.TryParse(idVal.ToString(), out int id))
        {
            return null;
        }

        foreach (Rezervasyon r in _listelenenRezervasyonlar)
        {
            if (r.Id == id)
            {
                return r;
            }
        }

        return null;
    }

    private void DgvRezervasyonlar_SelectionChanged(object? sender, EventArgs e)
    {
        if (DesignMode)
        {
            return;
        }

        Rezervasyon? rez = SeciliRezervasyonGetir();
        if (rez == null)
        {
            return;
        }

        string notMetni = string.IsNullOrWhiteSpace(rez.Notlar) ? "-" : rez.Notlar;
        lblSeciliRezDetay.Text =
            $"#{rez.Id}  •  {rez.TesisAdi} / {rez.SahaAdi}  •  {rez.MusteriAdi} ({rez.MusteriTelefon})  •  " +
            $"Durum: {Rezervasyon.DurumMetniGetir(rez.Durum)}\nNot: {notMetni}";

        EkipmanKolonlariniHazirla();
        dgvRezEkipmanlari.Rows.Clear();

        foreach (RezervasyonEkipman eq in rez.Ekipmanlar)
        {
            dgvRezEkipmanlari.Rows.Add(
                eq.EkipmanAdi,
                eq.Adet,
                $"{eq.BirimUcret:N2} ₺",
                $"{eq.AraToplam:N2} ₺");
        }
    }

    private void DurumIslemiUygula(RezervasyonDurumu hedefDurum)
    {
        if (_rezervasyonServisi == null)
        {
            return;
        }

        Rezervasyon? rez = SeciliRezervasyonGetir();
        if (rez == null)
        {
            MessageBox.Show("Lütfen listeden bir rezervasyon seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string islemAdi;
            switch (hedefDurum)
            {
                case RezervasyonDurumu.Onaylandi:
                    _rezervasyonServisi.RezervasyonOnayla(rez.Id);
                    islemAdi = "onaylama";
                    break;
                case RezervasyonDurumu.Tamamlandi:
                    _rezervasyonServisi.RezervasyonTamamla(rez.Id);
                    islemAdi = "tamamlama";
                    break;
                case RezervasyonDurumu.IptalEdildi:
                    _rezervasyonServisi.RezervasyonIptalEt(rez.Id);
                    islemAdi = "iptal etme";
                    break;
                default:
                    return;
            }

            RezervasyonlariYukle();
            SaatDilimleriniYenile();
            MessageBox.Show($"Rezervasyon #{rez.Id} için {islemAdi} işlemi tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "İşlem Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnRezervasyonGuncelle_Click(object? sender, EventArgs e)
    {
        if (DesignMode || _tesisServisi == null || _musteriServisi == null || _ekipmanServisi == null || _rezervasyonServisi == null)
        {
            return;
        }

        Rezervasyon? rez = SeciliRezervasyonGetir();
        if (rez == null)
        {
            MessageBox.Show("Lütfen güncellenecek rezervasyonu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (rez.Durum == RezervasyonDurumu.Tamamlandi || rez.Durum == RezervasyonDurumu.IptalEdildi)
        {
            MessageBox.Show(
                $"{Rezervasyon.DurumMetniGetir(rez.Durum)} durumundaki rezervasyon güncellenemez.",
                "Güncelleme Engellendi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        using FrmRezervasyonGuncelle form = new(
            rez,
            _tesisServisi,
            _musteriServisi,
            _ekipmanServisi,
            _rezervasyonServisi);

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            RezervasyonlariYukle();
            SaatDilimleriniYenile();
        }
    }

    private void MusteriGridiniYukle()
    {
        if (_musteriServisi == null)
        {
            return;
        }

        try
        {
            List<Musteri> musteriler = _musteriServisi.MusterileriGetir(txtMusteriAra.Text);
            MusteriKolonlariniHazirla();
            dgvMusteriler.Rows.Clear();

            foreach (Musteri m in musteriler)
            {
                dgvMusteriler.Rows.Add(
                    m.Id,
                    m.AdSoyad,
                    m.Telefon,
                    m.Eposta != null ? m.Eposta : "-",
                    m.KayitTarihi.ToString("dd.MM.yyyy"));
            }

            if (musteriler.Count == 0)
            {
                MusteriFormunuTemizle();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Müşteriler yüklenirken hata oluştu:\n\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvMusteriler_SelectionChanged(object? sender, EventArgs e)
    {
        if (DesignMode || _musteriServisi == null || dgvMusteriler.CurrentRow == null)
        {
            return;
        }

        object? idVal = dgvMusteriler.CurrentRow.Cells["Id"].Value;
        if (idVal == null || !int.TryParse(idVal.ToString(), out int id))
        {
            return;
        }

        Musteri? musteri = _musteriServisi.MusteriGetir(id);
        if (musteri == null)
        {
            return;
        }

        _seciliMusteriId = musteri.Id;
        txtMusteriAd.Text = musteri.AdSoyad;
        txtMusteriTel.Text = musteri.Telefon;
        txtMusteriEposta.Text = musteri.Eposta != null ? musteri.Eposta : string.Empty;
    }

    private void BtnMusteriEkle_Click(object? sender, EventArgs e)
    {
        if (DesignMode || _musteriServisi == null)
        {
            return;
        }

        try
        {
            _musteriServisi.MusteriEkle(
                txtMusteriAd.Text,
                txtMusteriTel.Text,
                txtMusteriEposta.Text);

            MusteriGridiniYukle();
            MusteriFormunuTemizle();
            MessageBox.Show("Yeni müşteri başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Müşteri Eklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnMusteriGuncelle_Click(object? sender, EventArgs e)
    {
        if (DesignMode || _musteriServisi == null)
        {
            return;
        }

        if (!_seciliMusteriId.HasValue)
        {
            MessageBox.Show("Lütfen tablodan güncellenecek müşteriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _musteriServisi.MusteriGuncelle(
                _seciliMusteriId.Value,
                txtMusteriAd.Text,
                txtMusteriTel.Text,
                txtMusteriEposta.Text);

            MusteriGridiniYukle();
            RezervasyonlariYukle();
            MessageBox.Show("Müşteri bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Müşteri Güncellenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnMusteriSil_Click(object? sender, EventArgs e)
    {
        if (DesignMode || _musteriServisi == null)
        {
            return;
        }

        if (!_seciliMusteriId.HasValue)
        {
            MessageBox.Show("Lütfen tablodan silinecek müşteriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult onay = MessageBox.Show(
            $"'{txtMusteriAd.Text}' adlı müşteriyi silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _musteriServisi.MusteriSil(_seciliMusteriId.Value);
            MusteriFormunuTemizle();
            MusteriGridiniYukle();
            MessageBox.Show("Müşteri başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Müşteri Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void MusteriFormunuTemizle()
    {
        _seciliMusteriId = null;
        txtMusteriAd.Clear();
        txtMusteriTel.Clear();
        txtMusteriEposta.Clear();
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
            ? Color.FromArgb(20, 83, 45)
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

        using Pen borderPen = new(Color.FromArgb(226, 232, 240));
        e.Graphics.DrawLine(borderPen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

        TextRenderer.DrawText(
            e.Graphics,
            dilim.GorunumMetni,
            e.Font != null ? e.Font : Font,
            new Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height),
            yaziRengi,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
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
