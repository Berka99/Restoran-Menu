using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestoranAdminPOS
{
    public partial class MasaTabletForm : Form
    {
        int _masaId;
        string _masaNo;
        System.Windows.Forms.Timer _saniyeTimer;
        int _kalanSaniye = 10;
        PictureBox _picQR;
        Label _lblSayac;
        string _evIpAdresim = "192.168.1.15";

        public MasaTabletForm()
        {
            InitializeComponent();
        }

        public MasaTabletForm(int masaId, string masaNo)
        {
            InitializeComponent();
            _masaId = masaId;
            _masaNo = masaNo.ToUpper().Replace("MASA", "").Trim();
            this.Load += MasaTabletForm_Load;
            this.FormClosing += MasaTabletForm_FormClosing;
        }

        private void MasaTabletForm_Load(object sender, EventArgs e)
        {
            this.Text = "📱 Masa " + _masaNo + " Güvenli QR Ekranı";
            this.Size = new Size(450, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);

            Label lblBaslik = new Label
            {
                Text = "MASA " + _masaNo,
                Font = new Font("Segoe UI Black", 26, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 40),
                Dock = DockStyle.Top,
                Height = 80,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Panel pnlQR = new Panel
            {
                Size = new Size(320, 320),
                Location = new Point((this.ClientSize.Width - 320) / 2, 90),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            _picQR = new PictureBox
            {
                Size = new Size(300, 300),
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            pnlQR.Controls.Add(_picQR);

            _lblSayac = new Label
            {
                Text = $"⏳ QR Kodun Değişmesine: {_kalanSaniye} Saniye",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(252, 96, 118),
                Location = new Point(0, 430),
                Size = new Size(this.ClientSize.Width, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblBilgi = new Label
            {
                Text = "QR kod sürekli yenilenmektedir.\nLütfen telefonunuzun kamerasıyla okutun.",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Gray,
                Location = new Point(0, 480),
                Size = new Size(this.ClientSize.Width, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };

            this.Controls.Add(lblBaslik);
            this.Controls.Add(pnlQR);
            this.Controls.Add(_lblSayac);
            this.Controls.Add(lblBilgi);

            QrGuncelle();

            _saniyeTimer = new System.Windows.Forms.Timer();
            _saniyeTimer.Interval = 1000;
            _saniyeTimer.Tick += (s, ev) =>
            {
                _kalanSaniye--;
                if (_kalanSaniye <= 0)
                {
                    QrGuncelle();
                    _kalanSaniye = 10;
                }
                _lblSayac.Text = $"⏳ QR Kodun Değişmesine: {_kalanSaniye} Saniye";
            };
            _saniyeTimer.Start();
        }

        private void QrGuncelle()
        {
         
            string token = DateTime.Now.ToString("yyyyMMddHHmm");
            string url = $"http://{_evIpAdresim}:5000/Home/Index?masaId={_masaId}&token={token}";
            _picQR.ImageLocation = $"https://api.qrserver.com/v1/create-qr-code/?size=300x300&data={Uri.EscapeDataString(url)}";
        }

        private void MasaTabletForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_saniyeTimer != null)
            {
                _saniyeTimer.Stop();
                _saniyeTimer.Dispose();
            }
        }
    }
}