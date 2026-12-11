using Microsoft.EntityFrameworkCore;
using RestoranAdminPOS.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RestoranAdminPOS
{
    public partial class FrmGiris : Form
    {
        RestoranVtContext _db = new RestoranVtContext();
        TextBox txtKadi, txtSifre;
        Button btnGiris;

        public FrmGiris()
        {

            _db.Database.EnsureCreated();

            if (!_db.Kullanicilars.Any())
            {
                _db.Kullanicilars.Add(new Kullanicilar { Kadi = "admin", Sifre = "1234" });
                _db.SaveChanges();
            }

            if (!_db.Urunlers.Any())
            {
                _db.Urunlers.Add(new Urunler { UrunAdi = "Filtre Kahve", BirimFiyat = 80 });
                _db.Urunlers.Add(new Urunler { UrunAdi = "Latte", BirimFiyat = 100 });
                _db.Urunlers.Add(new Urunler { UrunAdi = "San Sebastian", BirimFiyat = 150 });
                _db.SaveChanges();
            }

            this.Size = new Size(400, 550);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 18); 
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 30, 30));

            Label lblKapat = new Label { Text = "✕", ForeColor = Color.Gray, Font = new Font("Segoe UI", 14, FontStyle.Bold), Cursor = Cursors.Hand, Location = new Point(360, 15), AutoSize = true };
            lblKapat.Click += (s, e) => Application.Exit();
            this.Controls.Add(lblKapat);

            Label lblLogo = new Label { Text = "CAFE PRO", ForeColor = Color.FromArgb(222, 255, 154), Font = new Font("Segoe UI Black", 28, FontStyle.Bold), Location = new Point(0, 80), Size = new Size(400, 60), TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblLogo);

            Label lblWelcome = new Label { Text = "Sisteme giriş yapmak için bilgilerinizi girin.", ForeColor = Color.Gray, Font = new Font("Segoe UI", 10), Location = new Point(0, 140), Size = new Size(400, 30), TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblWelcome);

            txtKadi = new TextBox { Width = 300, Height = 45, Location = new Point(50, 220), BackColor = Color.FromArgb(30, 30, 30), ForeColor = Color.White, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "Kullanıcı Adı" };
            this.Controls.Add(txtKadi);

            txtSifre = new TextBox { Width = 300, Height = 45, Location = new Point(50, 280), BackColor = Color.FromArgb(30, 30, 30), ForeColor = Color.White, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = true, PlaceholderText = "Şifre" };
            this.Controls.Add(txtSifre);

            btnGiris = new Button { Text = "GİRİŞ YAP", Width = 300, Height = 55, Location = new Point(50, 370), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(222, 255, 154), ForeColor = Color.Black, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand };
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.Click += BtnGiris_Click;
            this.Controls.Add(btnGiris);
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            var user = _db.Kullanicilars.FirstOrDefault(x => x.Kadi == txtKadi.Text && x.Sifre == txtSifre.Text);
            if (user != null)
            {
                this.Hide();
                new Form1().Show(); 
            }
            else
            {
                MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Resto Pro Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);
    }
}