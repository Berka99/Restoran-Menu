using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using RestoranAdminPOS.Models;

namespace RestoranAdminPOS
{
    public partial class Form1 : Form
    {
        RestoranVtContext _db = new RestoranVtContext();
        int _seciliMasaId = -1;
        string _aktifBolge = "TÜMÜ";
        List<int> _odemeBildirilenMasalar = new List<int>();
        System.Windows.Forms.Timer radar = new System.Windows.Forms.Timer();

        FlowLayoutPanel ui_flowMasalar;
        Label lblLogo;
        Label ui_lblSeciliMasa;
        Label ui_lblAdisyonBaslik;
        ListBox ui_listBoxAdisyon;
        Button btnTabletAc;
        Button btnHesapKapat;

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            this.Text = "CAFE PRO | Light Pos";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            _db.Database.EnsureCreated();
            _db.Database.ExecuteSqlRaw("IF COL_LENGTH('Siparisler', 'SiparisNotu') IS NULL ALTER TABLE Siparisler ADD SiparisNotu NVARCHAR(255) NULL;");
            _db.Database.ExecuteSqlRaw("IF COL_LENGTH('Siparisler', 'Odendi') IS NULL ALTER TABLE Siparisler ADD Odendi BIT NOT NULL DEFAULT 0;");
            _db.Database.ExecuteSqlRaw("IF COL_LENGTH('Masalar', 'OdenenTutar') IS NULL ALTER TABLE Masalar ADD OdenenTutar DECIMAL(18,2) NOT NULL DEFAULT 0;");
            _db.Database.ExecuteSqlRaw("IF COL_LENGTH('Siparisler', 'SandalyeNo') IS NULL ALTER TABLE Siparisler ADD SandalyeNo NVARCHAR(10) NULL;");
            _db.Database.ExecuteSqlRaw("IF OBJECT_ID('Kullanicilar', 'U') IS NULL CREATE TABLE Kullanicilar (Id INT PRIMARY KEY IDENTITY, Kadi NVARCHAR(50), Sifre NVARCHAR(50));");
            _db.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM Kullanicilar) INSERT INTO Kullanicilar (Kadi, Sifre) VALUES ('admin', '1234');");

            MasalariOtomatikDiz();
            ArayuzuKodlaCiz();

            radar.Interval = 3000;
            radar.Tick += (s, ev) => { SiparisRadari(); };
            radar.Start();

            MasalariCiz(_aktifBolge);
            AdisyonGetir();
        }


        private void ArayuzuKodlaCiz()
        {
            this.Controls.Clear();

            Panel solMenu = new Panel { Width = 380, Dock = DockStyle.Left, BackColor = Color.White, Padding = new Padding(20) };
            Panel sagMenu = new Panel { Width = 300, Dock = DockStyle.Right, BackColor = Color.White, Padding = new Padding(20, 30, 20, 20) };
            ui_flowMasalar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(30), BackColor = Color.FromArgb(245, 246, 250) };

            this.Controls.Add(solMenu);
            this.Controls.Add(sagMenu);
            this.Controls.Add(ui_flowMasalar);

            solMenu.SendToBack();

            sagMenu.SendToBack();
            ui_flowMasalar.BringToFront();

            lblLogo = new Label { Text = "CAFE PRO", ForeColor = Color.FromArgb(252, 96, 118), Font = new Font("Segoe UI Black", 24, FontStyle.Bold), Dock = DockStyle.Top, Height = 80, TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand };
            lblLogo.Click += (s, e) => { _seciliMasaId = -1; AdisyonGetir(); };

            ui_lblSeciliMasa = new Label { Text = "MASA: -", ForeColor = Color.FromArgb(40, 40, 40), Font = new Font("Segoe UI", 16, FontStyle.Bold), Dock = DockStyle.Top, Height = 50, TextAlign = ContentAlignment.MiddleLeft };
            ui_lblAdisyonBaslik = new Label { Text = "0 ÜRÜN", ForeColor = Color.Gray, Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleLeft };
            ui_listBoxAdisyon = new ListBox { Dock = DockStyle.Fill, BackColor = Color.White, ForeColor = Color.FromArgb(40, 40, 40), Font = new Font("Consolas", 13, FontStyle.Regular), BorderStyle = BorderStyle.None };

            Panel bosluk = new Panel { Dock = DockStyle.Bottom, Height = 20 };

            btnTabletAc = new Button { Text = "📱 TABLETİ AÇ", Dock = DockStyle.Bottom, Height = 50, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand, Visible = false };
            btnTabletAc.FlatAppearance.BorderSize = 0;

            btnTabletAc.Paint += (sender, e) => {
                System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(btnTabletAc.ClientRectangle, Color.FromArgb(255, 117, 140), Color.FromArgb(255, 126, 179), 45F);
                e.Graphics.FillRectangle(brush, btnTabletAc.ClientRectangle);
                TextRenderer.DrawText(e.Graphics, btnTabletAc.Text, btnTabletAc.Font, btnTabletAc.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            btnTabletAc.Click += (s, e) => {
                if (_seciliMasaId != -1)
                {
                    var masa = _db.Masalars.Find(_seciliMasaId);
                    if (masa != null) new MasaTabletForm(masa.MasaId, masa.MasaNo).Show();
                }
            };

            Panel bosluk2 = new Panel { Dock = DockStyle.Bottom, Height = 10 };

            btnHesapKapat = new Button { Text = "💳 HESABI KAPAT", Dock = DockStyle.Bottom, Height = 70, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(252, 96, 118), ForeColor = Color.White, Font = new Font("Segoe UI", 14, FontStyle.Bold), Cursor = Cursors.Hand, Visible = false };
            btnHesapKapat.FlatAppearance.BorderSize = 0;
            btnHesapKapat.Click += BtnHesapKapat_Click;

            solMenu.Controls.Add(ui_listBoxAdisyon);
            solMenu.Controls.Add(ui_lblAdisyonBaslik);
            solMenu.Controls.Add(ui_lblSeciliMasa);
            solMenu.Controls.Add(lblLogo);
            solMenu.Controls.Add(btnTabletAc);
            solMenu.Controls.Add(bosluk2);
            solMenu.Controls.Add(bosluk);
            solMenu.Controls.Add(btnHesapKapat);

            Label lblBolge = new Label { Text = "BÖLGELER", ForeColor = Color.Gray, Font = new Font("Segoe UI", 14, FontStyle.Bold), Dock = DockStyle.Top, Height = 50, TextAlign = ContentAlignment.MiddleCenter };
            FlowLayoutPanel flowSag = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(15, 20, 0, 0) };

            sagMenu.Controls.Add(flowSag);
            sagMenu.Controls.Add(lblBolge);
            lblBolge.BringToFront();

            Button FiltreButonuYarat(string isim)
            {
                Button btn = new Button { Text = isim, Width = 230, Height = 70, Margin = new Padding(0, 0, 0, 15), FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(60, 60, 60), BackColor = Color.FromArgb(235, 235, 240), Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => {
                    _aktifBolge = isim;
                    foreach (Control c in flowSag.Controls) if (c is Button b) { b.BackColor = Color.FromArgb(235, 235, 240); b.ForeColor = Color.FromArgb(60, 60, 60); }
                    btn.BackColor = Color.FromArgb(252, 96, 118);
                    btn.ForeColor = Color.White;
                    MasalariCiz(_aktifBolge);
                };
                return btn;
            }

            flowSag.Controls.Add(FiltreButonuYarat("TÜMÜ"));
            flowSag.Controls.Add(FiltreButonuYarat("SALON"));
            flowSag.Controls.Add(FiltreButonuYarat("TERAS"));
            flowSag.Controls.Add(FiltreButonuYarat("BAHÇE"));

            if (flowSag.Controls.Count > 0)
            {
                flowSag.Controls[0].BackColor = Color.FromArgb(252, 96, 118);
                flowSag.Controls[0].ForeColor = Color.White;
            }
        }

        private void MasalariCiz(string bolgeFiltresi)
        {
            if (ui_flowMasalar == null) return;
            ui_flowMasalar.Controls.Clear();
            var masalar = _db.Masalars.ToList();

            if (bolgeFiltresi != "TÜMÜ") { masalar = masalar.Where(m => m.Bolge == bolgeFiltresi).ToList(); }

            foreach (var masa in masalar)
            {
                Button btn = new Button
                {
                    Text = masa.MasaNo + (masa.Durum == 2 ? "\n\n🔔 YENİ!" : ""),
                    Width = 215,
                    Height = 150,
                    Margin = new Padding(12),
                    Tag = masa.MasaId,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };

                if (masa.Durum == 0)
                {
                    btn.BackColor = Color.White;
                    btn.ForeColor = Color.FromArgb(60, 60, 60);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(220, 220, 225);
                }
                else if (masa.Durum == 1)
                {
                    btn.BackColor = Color.FromArgb(243, 156, 18);
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
                }
                else if (masa.Durum == 2)
                {
                    btn.BackColor = Color.FromArgb(252, 96, 118);
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(255, 120, 140);
                }
                else if (masa.Durum == 3)
                {
                    btn.BackColor = Color.FromArgb(46, 204, 113);
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(39, 174, 96);
                    btn.Text = masa.MasaNo + "\n\n✅ ÖDENDİ";
                }

                btn.Click += (s, e) => { _seciliMasaId = (int)((Button)s).Tag; AdisyonGetir(); };
                ui_flowMasalar.Controls.Add(btn);
            }
        }

        private void SiparisRadari()
        {
            var masalar = _db.Masalars.ToList();
            bool arayuzuYenile = false;

            foreach (var masa in masalar)
            {
                _db.Entry(masa).Reload();

                if (masa.Durum == 2)
                {
                    System.Media.SystemSounds.Beep.Play();
                    arayuzuYenile = true;
                }
                else if (masa.Durum == 3 && !_odemeBildirilenMasalar.Contains(masa.MasaId))
                {
                    System.Media.SystemSounds.Asterisk.Play();
                    _odemeBildirilenMasalar.Add(masa.MasaId);
                    arayuzuYenile = true;
                }
            }

            if (arayuzuYenile) MasalariCiz(_aktifBolge);
            if (_seciliMasaId != -1) AdisyonGetir();
        }

        private void AdisyonGetir()
        {
            if (_seciliMasaId == -1) { GenelAdisyonGetir(); return; }

            var masa = _db.Masalars.Find(_seciliMasaId);
            if (masa != null)
            {
                _db.Entry(masa).Reload();
                if (masa.Durum == 2)
                {
                    masa.Durum = 1;
                    _db.SaveChanges();
                }
            }

            ui_lblSeciliMasa.Text = "MASA: " + (masa != null ? masa.MasaNo : "");
            btnTabletAc.Text = $"📱 {(masa != null ? masa.MasaNo : "")} EKRANINI AÇ";
            btnTabletAc.Visible = true;

            var siparisler = _db.Siparislers.Where(x => x.MasaId == _seciliMasaId)
                                .Join(_db.Urunlers, s => s.UrunId, u => u.UrunId, (s, u) => new {
                                    Ad = u.UrunAdi,
                                    Fiyat = s.Tutar,
                                    Not = s.SiparisNotu,
                                    Odendi = s.Odendi,
                                    Sandalye = s.SandalyeNo
                                }).ToList();

            ui_listBoxAdisyon.BeginUpdate();
            ui_listBoxAdisyon.Items.Clear();

            decimal toplam = 0, odenenUrunlerToplami = 0;
            int urunSayisi = 0;
            string gecerliNot = "";

            foreach (var item in siparisler)
            {
                string durum = item.Odendi ? "✅ [ÖDENDİ] " : "- ";
                string sandalyeTag = !string.IsNullOrEmpty(item.Sandalye) ? $"[{item.Sandalye}] " : "";

                ui_listBoxAdisyon.Items.Add($"{durum}{sandalyeTag}{item.Ad}  |  {item.Fiyat} ₺");

                if (!string.IsNullOrEmpty(item.Not)) gecerliNot = item.Not;
                toplam += item.Fiyat;
                if (item.Odendi) odenenUrunlerToplami += item.Fiyat;
                urunSayisi++;
            }

            ui_lblAdisyonBaslik.Text = $"{urunSayisi} ÜRÜN";
            ui_listBoxAdisyon.Items.Add("------------------------");
            if (!string.IsNullOrEmpty(gecerliNot)) { ui_listBoxAdisyon.Items.Add($"📝 NOT: {gecerliNot}"); ui_listBoxAdisyon.Items.Add("------------------------"); }

            decimal havuzParasi = masa != null ? masa.OdenenTutar : 0;
            decimal toplamOdenen = odenenUrunlerToplami + havuzParasi;
            decimal kalanHesap = toplam - toplamOdenen;

            ui_listBoxAdisyon.Items.Add($"GENEL TOPLAM : {toplam} ₺");
            if (toplamOdenen > 0)
            {
                ui_listBoxAdisyon.Items.Add($"💳 ÖDENEN    : {toplamOdenen} ₺");
                ui_listBoxAdisyon.Items.Add($"⚠️ KALAN HESAP: {kalanHesap} ₺");
            }

            ui_listBoxAdisyon.EndUpdate();
            btnHesapKapat.Visible = true;

            if (kalanHesap <= 0 && toplam > 0)
            {
                btnHesapKapat.Text = "🧾 FİŞ ÇIKAR VE MASAYI BOŞALT";
                btnHesapKapat.BackColor = Color.FromArgb(39, 174, 96);
            }
            else
            {
                btnHesapKapat.Text = "💳 HESABI KAPAT";
                btnHesapKapat.BackColor = Color.FromArgb(252, 96, 118);
            }
        }

        private void BtnHesapKapat_Click(object sender, EventArgs e)
        {
            if (_seciliMasaId == -1) return;

            var masa = _db.Masalars.Find(_seciliMasaId);
            if (masa != null)
            {
                if (btnHesapKapat.Text.Contains("FİŞ ÇIKAR"))
                {
                    MessageBox.Show($"{masa.MasaNo} numaralı masanın adisyon fişi başarıyla yazıcıya gönderildi!\n\nMasa şimdi temizleniyor...", "🧾 Fiş Yazdırıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                masa.Durum = 0;
                masa.OdenenTutar = 0;
                _odemeBildirilenMasalar.Remove(masa.MasaId);
            }

            var siparisler = _db.Siparislers.Where(x => x.MasaId == _seciliMasaId).ToList();
            _db.Siparislers.RemoveRange(siparisler);
            _db.SaveChanges();

            _seciliMasaId = -1;
            AdisyonGetir();
            MasalariCiz(_aktifBolge);
        }

        private void GenelAdisyonGetir()
        {
            ui_lblSeciliMasa.Text = "GENEL DURUM";
            btnTabletAc.Visible = false;
            btnHesapKapat.Visible = false;

            ui_listBoxAdisyon.BeginUpdate();
            ui_listBoxAdisyon.Items.Clear();

            var aktifMasalar = _db.Masalars.Where(m => m.Durum > 0).ToList();
            int toplamUrun = 0;
            decimal genelCiro = 0;

            foreach (var masa in aktifMasalar)
            {
                var masaSiparisleri = _db.Siparislers.Where(s => s.MasaId == masa.MasaId).ToList();
                int masaUrunAdedi = masaSiparisleri.Count;
                decimal masaToplam = masaSiparisleri.Sum(s => s.Tutar);

                if (masaUrunAdedi > 0 || masa.OdenenTutar > 0)
                {
                    string masaAdi = "MASA " + masa.MasaNo;
                    ui_listBoxAdisyon.Items.Add($"{masaAdi} | {masaUrunAdedi} Ürün | {masaToplam} ₺");
                    toplamUrun += masaUrunAdedi;
                    genelCiro += masaToplam;
                }
            }

            ui_listBoxAdisyon.Items.Add("------------------------");
            ui_listBoxAdisyon.Items.Add($"💰 GENEL CİRO: {genelCiro} ₺");
            ui_lblAdisyonBaslik.Text = $"{toplamUrun} AKTİF ÜRÜN";

            ui_listBoxAdisyon.EndUpdate();
        }

        private void MasalariOtomatikDiz()
        {
            _db.Database.ExecuteSqlRaw("UPDATE Masalar SET OdenenTutar = 0");

            if (!_db.Masalars.Any())
            {
                for (int i = 1; i <= 20; i++)
                {
                    _db.Masalars.Add(new Masalar { MasaNo = i.ToString(), Durum = 0, Bolge = (i <= 10 ? "SALON" : "TERAS") });
                }
                _db.SaveChanges();
            }
        }
    }
}