using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusteriQRMenu.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace MusteriQRMenu.Controllers
{
    public class GelenSiparisModel
    {
        public int MasaId { get; set; }
        public string SiparisNotu { get; set; }
        public List<int> UrunIdleri { get; set; }

        List<int> _odemeBildirilenMasalar = new List<int>();
    }

    public class OdemeTalebiModel
    {
        public int MasaId { get; set; }
        public string Yontem { get; set; }
        public decimal OdenenTutar { get; set; }
        public bool HesapKapandi { get; set; }
    }

public class HomeController : Controller
{
    private readonly RestoranVtContext _db = new RestoranVtContext();
    private readonly string _guvenlikAnahtari;

    public HomeController(IConfiguration configuration)
    {
        _guvenlikAnahtari = configuration["GuvenlikAyarlari:Anahtar"] ?? "OrnekGizliAnahtar_Degistiriniz";
    }        public IActionResult Index(int masaId, string token, string seciliSandalye = null)
        {
            bool yetkili = false;

            if (TokenGecerliMi(masaId, token))
            {
                yetkili = true;
                CookieOptions options = new CookieOptions { Expires = DateTime.Now.AddHours(3) };
                Response.Cookies.Append("RestoMasa_" + masaId, "Gecerli", options);
            }
            else if (Request.Cookies["RestoMasa_" + masaId] == "Gecerli")
            {
                yetkili = true;
            }

            if (!yetkili) return Content("⚠️ QR Kodun süresi dolmuş veya geçersiz! Lütfen masadaki güncel kodu tekrar okutun.");

            if (!string.IsNullOrEmpty(seciliSandalye))
            {
                CookieOptions opt = new CookieOptions { Expires = DateTime.Now.AddHours(3) };
                Response.Cookies.Append("RestoMasa_" + masaId + "_Sandalye", seciliSandalye, opt);
                return RedirectToAction("Index", new { masaId = masaId, token = token });
            }

            string sandalye = Request.Cookies["RestoMasa_" + masaId + "_Sandalye"];
            ViewBag.SandalyeSecildiMi = !string.IsNullOrEmpty(sandalye);
            ViewBag.SandalyeNo = sandalye;

            ViewBag.MasaId = masaId;
            ViewBag.Token = token;

            var menum = _db.Kategorilers.Include(k => k.Urunlers).ToList();
            return View(menum);
        }

        [HttpPost]
        public IActionResult SepetiOnayla([FromBody] GelenSiparisModel veri)
        {
            var masa = _db.Masalars.Find(veri.MasaId);
            if (masa == null) return Json(new { success = false, mesaj = "Masa bulunamadı." });

            string musteriSandalyesi = Request.Cookies["RestoMasa_" + veri.MasaId + "_Sandalye"] ?? "Ortak";

            foreach (var urunId in veri.UrunIdleri)
            {
                var urun = _db.Urunlers.Find(urunId);
                if (urun != null)
                {
                    _db.Siparislers.Add(new Siparisler
                    {
                        MasaId = veri.MasaId,
                        UrunId = urunId,
                        SiparisNotu = veri.SiparisNotu,
                        Tutar = urun.BirimFiyat,
                        Durum = 0,
                        Odendi = false,
                        SandalyeNo = musteriSandalyesi
                    });
                }
            }
            masa.Durum = 2;
            _db.SaveChanges();
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult OdemeTalebi([FromBody] OdemeTalebiModel data)
        {
            var masa = _db.Masalars.Find(data.MasaId);
            if (masa != null)
            {
                masa.OdenenTutar += data.OdenenTutar;

                if (data.HesapKapandi)
                {
                    masa.Durum = 3;
                }
                else
                {
                    masa.Durum = 2;
                }

                _db.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false, mesaj = "Masa bulunamadı." });
        }

        public IActionResult OdemeEkrani(int masaId, string token)
        {
            var masa = _db.Masalars.Find(masaId);
            if (masa == null) return Content("Masa bulunamadı.");

            var siparisler = _db.Siparislers
                                .Where(x => x.MasaId == masaId && x.Odendi == false)
                                .Join(_db.Urunlers, s => s.UrunId, u => u.UrunId, (s, u) => new {
                                    s.SiparisId,
                                    u.UrunAdi,
                                    Fiyat = s.Tutar
                                }).ToList();

            decimal odenenUrunler = _db.Siparislers.Where(x => x.MasaId == masaId && x.Odendi == true).Sum(x => x.Tutar);
            ViewBag.GercekOdenenTutar = masa.OdenenTutar + odenenUrunler;

            ViewBag.MasaId = masaId;
            ViewBag.Token = token;
            ViewBag.MasaNo = masa.MasaNo;
            ViewBag.OdenenTutar = masa.OdenenTutar;

            decimal toplamSiparisTutari = siparisler.Sum(x => x.Fiyat);
            ViewBag.KalanToplam = toplamSiparisTutari - masa.OdenenTutar;

            return View(siparisler);
        }

        [HttpPost]
        public IActionResult OdemeIsleminiTamamla(int masaId, string token, string seciliSiparisIdleri, string odenenMiktar)
        {
            var masa = _db.Masalars.Find(masaId);
            if (masa == null) return Json(new { basarili = false, mesaj = "Masa bulunamadı." });

            if (!string.IsNullOrEmpty(seciliSiparisIdleri))
            {
                if (masa.OdenenTutar > 0) return Json(new { basarili = false, mesaj = "Bu masada havuz ödemesi başlatıldığı için tekil ürün ödemesi yapılamaz." });

                var idListesi = seciliSiparisIdleri.Split(',').Select(int.Parse).ToList();
                var odenenSiparisler = _db.Siparislers.Where(x => idListesi.Contains(x.SiparisId)).ToList();
                foreach (var siparis in odenenSiparisler) { siparis.Odendi = true; }
            }
            else if (!string.IsNullOrEmpty(odenenMiktar))
            {
                string temizMiktarStr = odenenMiktar.Replace(".", ",");
                if (decimal.TryParse(temizMiktarStr, out decimal gercekMiktar)) { masa.OdenenTutar += gercekMiktar; }
            }

            _db.SaveChanges();

            var tumSiparisler = _db.Siparislers.Where(x => x.MasaId == masaId).ToList();
            decimal toplamHesap = tumSiparisler.Sum(x => x.Tutar);
            decimal odenenUrunlerToplami = tumSiparisler.Where(x => x.Odendi).Sum(x => x.Tutar);

            if (toplamHesap > 0 && (odenenUrunlerToplami + masa.OdenenTutar) >= toplamHesap)
            {
                masa.Durum = 3;
                _db.SaveChanges();
            }

            return Json(new { basarili = true });
        }

        private bool TokenGecerliMi(int masaId, string token)
        {
            string suAn = DateTime.Now.ToString("yyyyMMddHHmm");
            string birDakikaOnce = DateTime.Now.AddMinutes(-1).ToString("yyyyMMddHHmm");

            return (token == suAn || token == birDakikaOnce);
        }

        private string TokenUret(int masaId, long zaman)
        {
            string hamVeri = _guvenlikAnahtari + masaId + zaman;
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(hamVeri));
                return Convert.ToBase64String(hashBytes).Substring(0, 10).Replace("/", "X").Replace("+", "Y");
            }
        }
    }
}