using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace EczanemiBul.Pages
{
    public class IndexModel : PageModel
    {
        public string Arama { get; set; } = "";
        public List<string> Sonuclar { get; set; } = new();
        public bool NobetciAra { get; set; }
        public string IlacArama { get; set; } = "";
        public List<string> IlacSonuclari { get; set; } = new();
        public List<string> KonumSonuclari { get; set; } = new();
        public double? KullaniciEnlem { get; set; }
        public double? KullaniciBoylam { get; set; }
        public string EczaneHaritaJson { get; set; } = "[]";
        public List<EczaneHaritaBilgi> HaritaEczaneleri { get; set; } = new();
        public string DosyaMesaji { get; set; } = "";
        public List<string> AramaGecmisi { get; set; } = new();
        public List<string> KuyrukBilgisi { get; set; } = new();
        public string RotaMesaji { get; set; } = "";

        private const string GecmisCookie = "EczaneBulAramaGecmisi";
        private const double KampusEnlem = 40.9922;
        private const double KampusBoylam = 29.0697;

        private static readonly List<EczaneBilgi> _eczaneler = new()
        {
            new EczaneBilgi(
                "Gülçin Eczanesi", false, 40.9896, 29.0672, 5, 2, 5,
                "Dumlupınar Mah., Dr. Erkin Cad. No:36/B, Kadıköy",
                "Medeniyet Üniversitesi Göztepe Kampüsü'nden çıkıp Dr. Erkin Caddesi yönüne güneye doğru yaklaşık 350 metre yürüyün. Migros ve Özel Göztepe Hastanesi yanında sağda kalır.",
                "Kampüs çıkışından Dr. Erkin Caddesi'ne bağlanıp 350 metre düz ilerleyin; yolun sağ tarafında yer alır.",
                "Kampüs önünden geçen Göztepe yönlü otobüs veya minibüslerle 1 durak gidip Dr. Erkin Caddesi durağında inin."
            ),
            new EczaneBilgi(
                "Şehir Eczanesi", true, 40.9885, 29.0695, 6, 2, 6,
                "Merdivenköy Mah., Dr. Erkin Cad., Kadıköy",
                "Kampüsten çıkıp Dr. Erkin Caddesi boyunca Merdivenköy yönüne yaklaşık 450 metre düz yürüyün.",
                "Dr. Erkin Caddesi üzerinden Merdivenköy yönüne 450 metre ilerleyin; cadde üzerindedir.",
                "Göztepe Eğitim ve Araştırma Hastanesi yönüne giden İETT otobüslerine binip 1 durak sonra Merdivenköy durağında inin."
            ),
            new EczaneBilgi(
                "Pelikan Eczanesi", false, 40.9852, 29.0645, 12, 4, 8,
                "Göztepe Mah., Tütüncü Mehmet Efendi Cad. No:107, Kadıköy",
                "Kampüsten güneybatı yönünde Göztepe Köprüsü'ne doğru ilerleyip Tütüncü Mehmet Efendi Caddesi'ne bağlanın. Yaklaşık 900 metre sonra eczane solunuzda kalır.",
                "Dr. Erkin Caddesi'nden Fahrettin Kerim Gökay Caddesi'ne çıkın, ardından Tütüncü Mehmet Efendi Caddesi'ne dönerek 900 metre ilerleyin.",
                "Göztepe Metro / Köprü yönüne giden otobüslerle Tütüncü Mehmet Efendi Caddesi girişinde inip 2 dakika yürüyün."
            ),
            new EczaneBilgi(
                "Göztepe Merkez Eczanesi", true, 40.9838, 29.0632, 14, 5, 9,
                "Göztepe Mah., Tütüncü Mehmet Efendi Cad. No:81/A, Kadıköy",
                "Göztepe Köprüsü yönüne yürüyüp Tütüncü Mehmet Efendi Caddesi boyunca sahil istikametine devam edin (yaklaşık 1.1 km).",
                "Fahrettin Kerim Gökay Caddesi üzerinden Göztepe kavşağına inip Tütüncü Mehmet Efendi Caddesi'nden 300 metre devam edin.",
                "Kampüs yakınından 10B veya 14ES otobüsleriyle Göztepe durağına gelin, Tütüncü Mehmet Efendi Caddesi'nde 200 metre yürüyün."
            ),
            new EczaneBilgi(
                "Kadir Eczanesi", false, 40.9818, 29.0618, 17, 6, 11,
                "Göztepe Mah., Tütüncü Mehmet Efendi Cad. No:55/C, Kadıköy",
                "Tütüncü Mehmet Efendi Caddesi üzerinden Göztepe Marmaray yönüne yaklaşık 1.3 km yürüyün. 2M Migros hizasında 50 metre ileridedir.",
                "Fahrettin Kerim Gökay Caddesi'nden Tütüncü Mehmet Efendi Caddesi'ne dönüp Göztepe İstasyonu yönüne ilerleyin.",
                "Göztepe yönüne giden otobüs veya minibüslerle Tütüncü Mehmet Efendi Caddesi üzerinde 2M Migros durağında inip 50 metre yürüyün."
            ),
            new EczaneBilgi(
                "Merdivenköy Eczanesi", true, 40.9899, 29.0738, 7, 3, 6,
                "Merdivenköy Mah., Ressam Salih Ermez Cad. No:24, Kadıköy",
                "Kampüs çıkışından doğu yönüne doğru Ressam Salih Ermez Caddesi'ne geçin. Yaklaşık 500 metre ilerledikten sonra eczane sağ tarafınızda kalır.",
                "Dr. Erkin Caddesi'nden Merdivenköy yönüne dönüp Ressam Salih Ermez Caddesi boyunca 500 metre ilerleyin.",
                "Merdivenköy yönüne giden minibüs veya İETT hatlarına binip 1 durak sonra Ressam Salih Ermez durağında inin."
            ),
            new EczaneBilgi(
                "Fikirtepe Şifa Eczanesi", false, 40.9965, 29.0642, 10, 4, 7,
                "Eğitim Mah., Mandıra Cad. No:48/A, Kadıköy",
                "Kampüsten kuzeybatı yönünde Mandıra Caddesi'ne çıkın. Yaklaşık 750 metre düz yürüdüğünüzde cadde üzerinde solda yer alır.",
                "D-100 yan yoldan Fikirtepe / Mandıra Caddesi çıkışına bağlanıp 750 metre ilerleyin.",
                "Kadıköy yönüne giden otobüslerle Fikirtepe durağında inip Mandıra Caddesi'nden 3 dakika yürüyün."
            ),
            new EczaneBilgi(
                "Sahrayıcedid Eczanesi", false, 40.9862, 29.0815, 16, 6, 10,
                "Sahrayıcedid Mah., İnönü Cad. No:18, Kadıköy",
                "Merdivenköy üzerinden doğuya doğru İnönü Caddesi'ne ulaşın. Yaklaşık 1.2 km yürüyüşün ardından eczane cadde üzerindedir.",
                "Fahrettin Kerim Gökay Caddesi'nden doğu yönüne ilerleyip İnönü Caddesi sapağından girin.",
                "14ES veya 19S hatlarıyla Sahrayıcedid durağında inip 2 dakika yürüyün."
            ),
            new EczaneBilgi(
                "Çiftehavuzlar Eczanesi", true, 40.9765, 29.0610, 22, 8, 13,
                "Caddebostan Mah., Bağdat Cad. No:214, Kadıköy",
                "Tütüncü Mehmet Efendi Caddesi boyunca sahil yönüne inip Bağdat Caddesi'ne bağlanın (yaklaşık 1.8 km).",
                "Tütüncü Mehmet Efendi Caddesi'nden Göztepe Marmaray alt geçidini geçerek Bağdat Caddesi'ne çıkın.",
                "Göztepe yönlü otobüslerle Bağdat Caddesi'ne inip Çiftehavuzlar durağında inin."
            ),
            new EczaneBilgi(
                "Erenköy Sağlık Eczanesi", false, 40.9792, 29.0748, 19, 7, 12,
                "Erenköy Mah., Ethem Efendi Cad. No:62, Kadıköy",
                "Merdivenköy yönünden güneye inerek Ethem Efendi Caddesi'ne bağlanın. Yaklaşık 1.5 km sonra eczane solunuzda kalır.",
                "Fahrettin Kerim Gökay Caddesi üzerinden Erenköy kavşağına gelip Ethem Efendi Caddesi'ne dönün.",
                "Erenköy yönüne giden İETT otobüsleriyle Ethem Efendi durağında inip 100 metre yürüyün."
            )
        };

        private static readonly List<IlacBilgi> _ilaclar = new()
{
    new IlacBilgi("Parol", "Gülçin Eczanesi", true),
    new IlacBilgi("Parol", "Şehir Eczanesi", false),
    new IlacBilgi("Aspirin", "Pelikan Eczanesi", true),
    new IlacBilgi("Aspirin", "Göztepe Merkez Eczanesi", true),
    new IlacBilgi("Majezik", "Kadir Eczanesi", true),
    new IlacBilgi("Arveles", "Gülçin Eczanesi", true),
    new IlacBilgi("Arveles", "Pelikan Eczanesi", false),
    new IlacBilgi("Augmentin", "Şehir Eczanesi", true),
    new IlacBilgi("Augmentin", "Göztepe Merkez Eczanesi", false),
    new IlacBilgi("Nurofen", "Kadir Eczanesi", true),
    new IlacBilgi("Nurofen", "Gülçin Eczanesi", true),
    new IlacBilgi("Bepanthol", "Pelikan Eczanesi", true),
    new IlacBilgi("Calpol", "Şehir Eczanesi", true),
    new IlacBilgi("Dolorex", "Göztepe Merkez Eczanesi", true),
    new IlacBilgi("Dolorex", "Kadir Eczanesi", false),
    new IlacBilgi("Tylol Hot", "Gülçin Eczanesi", true)
};

        public IActionResult OnGet(
            string? arama,
            bool nobetci = false,
            string? ilac = null,
            double? enlem = null,
            double? boylam = null,
            bool geriAl = false,
            string? hedefEczane = null,
            string? format = null,
            string? sil = null)
        {
            if (format == "json")
            {
                var json = JsonSerializer.Serialize(
                    _eczaneler,
                    new JsonSerializerOptions { WriteIndented = true });

                return File(
                    Encoding.UTF8.GetBytes(json),
                    "application/json",
                    "eczaneler.json");
            }

            if (format == "csv")
            {
                var csv = new StringBuilder();

                csv.AppendLine("Ad,Nobetci,Enlem,Boylam,YurumeyleDakika,ArabaylaDakika,TopluTasimaDakika");

                foreach (var eczane in _eczaneler)
                {
                    csv.AppendLine(
                        $"{CsvTemizle(eczane.Ad)},{eczane.Nobetci},{eczane.Enlem.ToString(System.Globalization.CultureInfo.InvariantCulture)},{eczane.Boylam.ToString(System.Globalization.CultureInfo.InvariantCulture)},{eczane.YurumeyleDakika},{eczane.ArabaylaDakika},{eczane.TopluTasimaDakika}");
                }

                var dosya = Encoding.UTF8.GetPreamble()
                    .Concat(Encoding.UTF8.GetBytes(csv.ToString()))
                    .ToArray();

                return File(dosya, "text/csv", "eczaneler.csv");
            }

            Arama = arama?.Trim() ?? "";
            NobetciAra = nobetci;
            IlacArama = ilac?.Trim() ?? "";
            KullaniciEnlem = enlem;
            KullaniciBoylam = boylam;

            if (!string.IsNullOrWhiteSpace(sil))
            {
                _eczaneler.RemoveAll(e =>
                    e.Ad.Equals(sil.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            var gecmis = new Stack<string>();

            if (Request.Cookies.TryGetValue(GecmisCookie, out var cookieValue))
            {
                foreach (var item in cookieValue.Split('|', StringSplitOptions.RemoveEmptyEntries))
                    gecmis.Push(Uri.UnescapeDataString(item));
            }

            if (geriAl)
            {
                if (gecmis.Count > 0)
                    gecmis.Pop();

                Arama = gecmis.Count > 0 ? gecmis.Peek() : "";
            }
            else if (!string.IsNullOrWhiteSpace(Arama))
            {
                if (gecmis.Count == 0 || gecmis.Peek() != Arama)
                    gecmis.Push(Arama);
            }

            AramaGecmisi = gecmis.ToList();

            var cookieText = string.Join("|",
                gecmis.Reverse().Select(Uri.EscapeDataString));

            Response.Cookies.Append(
                GecmisCookie,
                cookieText,
                new CookieOptions
                {
                    HttpOnly = true,
                    SameSite = SameSiteMode.Lax,
                    IsEssential = true,
                    MaxAge = TimeSpan.FromDays(7)
                });

            var aramaKuyrugu = new Queue<string>();

            if (!string.IsNullOrWhiteSpace(Arama))
                aramaKuyrugu.Enqueue(Arama);

            if (NobetciAra)
                aramaKuyrugu.Enqueue("NÖBETÇİ");

            while (aramaKuyrugu.Count > 0)
            {
                string istek = aramaKuyrugu.Dequeue();
                KuyrukBilgisi.Add(istek + " isteği işlendi.");
            }

            var avl = new AvlAgaci();

            foreach (var eczane in _eczaneler)
                avl.Ekle(eczane.Ad);

            IEnumerable<EczaneBilgi> liste = _eczaneler;

            if (NobetciAra)
                liste = liste.Where(e => e.Nobetci);

            if (!string.IsNullOrWhiteSpace(Arama))
            {
                var eslesenler = avl.KismiAra(Arama);

                liste = liste.Where(e =>
                    eslesenler.Any(ad => ad.Equals(e.Ad, StringComparison.OrdinalIgnoreCase)));
            }

            Sonuclar = liste.Select(e => e.Ad + " (" + e.Adres + ")").ToList();

            if (!string.IsNullOrWhiteSpace(IlacArama))
            {
                var siraliIlaclar = _ilaclar
                    .Select(i => i.Ilac)
                    .Distinct()
                    .ToList();

                MergeSort(siraliIlaclar, 0, siraliIlaclar.Count - 1);

                int bulunanIndex = BinarySearch(siraliIlaclar, IlacArama);

                if (bulunanIndex >= 0)
                {
                    string bulunanIlac = siraliIlaclar[bulunanIndex];

                    IlacSonuclari = _ilaclar
                        .Where(i => i.Ilac.Equals(
                            bulunanIlac,
                            StringComparison.OrdinalIgnoreCase))
                        .Select(i => i.Eczane +
                            (i.Stok ? " - Stokta var" : " - Stokta yok"))
                        .ToList();
                }
            }

            HaritaEczaneleri = _eczaneler.Select(e =>
                new EczaneHaritaBilgi
                {
                    Ad = e.Ad,
                    Nobetci = e.Nobetci,
                    Enlem = e.Enlem,
                    Boylam = e.Boylam,
                    YurumeyleDakika = e.YurumeyleDakika,
                    ArabaylaDakika = e.ArabaylaDakika,
                    TopluTasimaDakika = e.TopluTasimaDakika,
                    Adres = e.Adres,
                    YurumeTarifi = e.YurumeTarifi,
                    ArabaTarifi = e.ArabaTarifi,
                    TopluTasimaTarifi = e.TopluTasimaTarifi
                }).ToList();

            EczaneHaritaJson = JsonSerializer.Serialize(
                HaritaEczaneleri,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

            if (enlem.HasValue && boylam.HasValue)
            {
                var yakinEczaneler = _eczaneler
                    .Select(e =>
                    {
                        double mesafe = MesafeHesapla(
                            enlem.Value,
                            boylam.Value,
                            e.Enlem,
                            e.Boylam);

                        int yurumeDk = Math.Max(1, (int)Math.Round((mesafe / 5.0) * 60));
                        int arabaDk = Math.Max(1, (int)Math.Round((mesafe / 25.0) * 60));
                        int topluDk = Math.Max(2, (int)Math.Round((mesafe / 15.0) * 60) + 3);

                        return (
                            Ad: e.Ad,
                            Mesafe: mesafe,
                            YurumeyleDakika: yurumeDk,
                            ArabaylaDakika: arabaDk,
                            TopluTasimaDakika: topluDk
                        );
                    })
                    .ToList();

                QuickSort(yakinEczaneler, 0, yakinEczaneler.Count - 1);

                KonumSonuclari = yakinEczaneler
                    .Select(e => e.Ad +
                        " - Yaklaşık " + e.Mesafe.ToString("F2") + " km" +
                        " - Yürüyerek: " + e.YurumeyleDakika + " dk" +
                        " - Arabayla: " + e.ArabaylaDakika + " dk" +
                        " - Toplu taşıma: " + e.TopluTasimaDakika + " dk")
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(hedefEczane))
            {
                var hedef = _eczaneler.FirstOrDefault(e =>
                    e.Ad.Equals(hedefEczane, StringComparison.OrdinalIgnoreCase));

                if (hedef != null)
                {
                    double baslangicEnlem = enlem ?? KampusEnlem;
                    double baslangicBoylam = boylam ?? KampusBoylam;

                    RotaMesaji = DijkstraRotaHesapla(
                        baslangicEnlem,
                        baslangicBoylam,
                        hedef);
                }
            }

            return Page();
        }

        public IActionResult OnPostDosyaYukle(IFormFile? veriDosyasi)
        {
            if (veriDosyasi == null || veriDosyasi.Length == 0)
            {
                DosyaMesaji = "Lütfen bir JSON veya CSV dosyası seçin.";
                return Page();
            }

            try
            {
                using var reader = new System.IO.StreamReader(
                    veriDosyasi.OpenReadStream(),
                    Encoding.UTF8);

                string icerik = reader.ReadToEnd();

                if (veriDosyasi.FileName.EndsWith(
                    ".json",
                    StringComparison.OrdinalIgnoreCase))
                {
                    var aktarilan = JsonSerializer.Deserialize<List<EczaneBilgi>>(
                        icerik,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                    if (aktarilan == null || aktarilan.Count == 0)
                    {
                        DosyaMesaji = "JSON dosyasında eczane bulunamadı.";
                        return Page();
                    }

                    _eczaneler.Clear();
                    _eczaneler.AddRange(aktarilan);
                }
                else if (veriDosyasi.FileName.EndsWith(
                    ".csv",
                    StringComparison.OrdinalIgnoreCase))
                {
                    var satirlar = icerik
                        .Split(new[] { "\r\n", "\n" },
                            StringSplitOptions.RemoveEmptyEntries)
                        .Skip(1);

                    var yeniEczaneler = new List<EczaneBilgi>();

                    foreach (var satir in satirlar)
                    {
                        var parcalar = satir.Split(',');

                        if (parcalar.Length < 7)
                            continue;

                        yeniEczaneler.Add(new EczaneBilgi(
                            parcalar[0],
                            bool.Parse(parcalar[1]),
                            double.Parse(parcalar[2],
                                System.Globalization.CultureInfo.InvariantCulture),
                            double.Parse(parcalar[3],
                                System.Globalization.CultureInfo.InvariantCulture),
                            int.Parse(parcalar[4]),
                            int.Parse(parcalar[5]),
                            int.Parse(parcalar[6])));
                    }

                    if (yeniEczaneler.Count == 0)
                    {
                        DosyaMesaji = "CSV dosyasında geçerli eczane bulunamadı.";
                        return Page();
                    }

                    _eczaneler.Clear();
                    _eczaneler.AddRange(yeniEczaneler);
                }
                else
                {
                    DosyaMesaji = "Yalnızca JSON veya CSV dosyası yükleyebilirsiniz.";
                    return Page();
                }

                DosyaMesaji = "Dosya başarıyla içe aktarıldı.";
            }
            catch
            {
                DosyaMesaji = "Dosya okunamadı. Dosya biçimini kontrol edin.";
            }

            return RedirectToPage();
        }

        private string DijkstraRotaHesapla(
            double baslangicEnlem,
            double baslangicBoylam,
            EczaneBilgi hedef)
        {
            if (_eczaneler.Count == 0)
                return "Rota için eczane bulunamadı.";

            var dugumler = _eczaneler.Select(e => e.Ad).ToList();

            var graf = new Dictionary<string, List<(string Hedef, double Mesafe)>>();

            foreach (var dugum in dugumler)
                graf[dugum] = new List<(string, double)>();

            for (int i = 0; i < _eczaneler.Count; i++)
            {
                for (int j = i + 1; j < _eczaneler.Count; j++)
                {
                    double mesafe = MesafeHesapla(
                        _eczaneler[i].Enlem,
                        _eczaneler[i].Boylam,
                        _eczaneler[j].Enlem,
                        _eczaneler[j].Boylam);

                    if (mesafe <= 1.5)
                    {
                        graf[_eczaneler[i].Ad].Add(
                            (_eczaneler[j].Ad, mesafe));

                        graf[_eczaneler[j].Ad].Add(
                            (_eczaneler[i].Ad, mesafe));
                    }
                }
            }

            var baslangic = _eczaneler
                .OrderBy(e => MesafeHesapla(
                    baslangicEnlem,
                    baslangicBoylam,
                    e.Enlem,
                    e.Boylam))
                .First();

            var mesafeler = new Dictionary<string, double>();
            var onceki = new Dictionary<string, string>();
            var ziyaretEdildi = new HashSet<string>();

            foreach (var dugum in dugumler)
                mesafeler[dugum] = double.PositiveInfinity;

            mesafeler[baslangic.Ad] = 0;

            for (int i = 0; i < dugumler.Count; i++)
            {
                string? enYakin = null;
                double enKucuk = double.PositiveInfinity;

                foreach (var dugum in dugumler)
                {
                    if (!ziyaretEdildi.Contains(dugum) &&
                        mesafeler[dugum] < enKucuk)
                    {
                        enKucuk = mesafeler[dugum];
                        enYakin = dugum;
                    }
                }

                if (enYakin == null)
                    break;

                if (enYakin == hedef.Ad)
                    break;

                ziyaretEdildi.Add(enYakin);

                foreach (var kenar in graf[enYakin])
                {
                    double yeniMesafe = mesafeler[enYakin] + kenar.Mesafe;

                    if (yeniMesafe < mesafeler[kenar.Hedef])
                    {
                        mesafeler[kenar.Hedef] = yeniMesafe;
                        onceki[kenar.Hedef] = enYakin;
                    }
                }
            }

            if (double.IsPositiveInfinity(mesafeler[hedef.Ad]))
            {
                if (baslangic.Ad == hedef.Ad)
                    return "Zaten başlangıç konumuna en yakın eczaneyi seçtiniz.";

                return "Bu eczaneye graf üzerinde rota bulunamadı.";
            }

            var yol = new List<string> { hedef.Ad };
            string mevcut = hedef.Ad;

            while (onceki.ContainsKey(mevcut))
            {
                mevcut = onceki[mevcut];
                yol.Add(mevcut);
            }

            yol.Reverse();

            double ilkMesafe = MesafeHesapla(
                baslangicEnlem,
                baslangicBoylam,
                baslangic.Enlem,
                baslangic.Boylam);

            double toplamMesafe = mesafeler[hedef.Ad] + ilkMesafe;

            return "Dijkstra ile bulunan düğüm yolu: " +
                string.Join(" → ", yol) +
                ". Yaklaşık toplam mesafe: " +
                toplamMesafe.ToString("F2") + " km.";
        }

        private void QuickSort(
            List<(string Ad, double Mesafe, int YurumeyleDakika,
                int ArabaylaDakika, int TopluTasimaDakika)> liste,
            int baslangic,
            int bitis)
        {
            if (baslangic >= bitis)
                return;

            double pivot = liste[bitis].Mesafe;
            int i = baslangic - 1;

            for (int j = baslangic; j < bitis; j++)
            {
                if (liste[j].Mesafe <= pivot)
                {
                    i++;
                    var gecici = liste[i];
                    liste[i] = liste[j];
                    liste[j] = gecici;
                }
            }

            var son = liste[i + 1];
            liste[i + 1] = liste[bitis];
            liste[bitis] = son;

            int pivotIndex = i + 1;

            QuickSort(liste, baslangic, pivotIndex - 1);
            QuickSort(liste, pivotIndex + 1, bitis);
        }

        private void MergeSort(List<string> liste, int sol, int sag)
        {
            if (sol >= sag)
                return;

            int orta = sol + (sag - sol) / 2;

            MergeSort(liste, sol, orta);
            MergeSort(liste, orta + 1, sag);
            Merge(liste, sol, orta, sag);
        }

        private void Merge(List<string> liste, int sol, int orta, int sag)
        {
            var solListe = liste.GetRange(sol, orta - sol + 1);
            var sagListe = liste.GetRange(orta + 1, sag - orta);

            int i = 0;
            int j = 0;
            int k = sol;

            while (i < solListe.Count && j < sagListe.Count)
            {
                if (string.Compare(
                    solListe[i],
                    sagListe[j],
                    StringComparison.OrdinalIgnoreCase) <= 0)
                {
                    liste[k++] = solListe[i++];
                }
                else
                {
                    liste[k++] = sagListe[j++];
                }
            }

            while (i < solListe.Count)
                liste[k++] = solListe[i++];

            while (j < sagListe.Count)
                liste[k++] = sagListe[j++];
        }

        private int BinarySearch(List<string> liste, string aranan)
        {
            int sol = 0;
            int sag = liste.Count - 1;

            while (sol <= sag)
            {
                int orta = sol + (sag - sol) / 2;

                int sonuc = string.Compare(
                    liste[orta],
                    aranan,
                    StringComparison.OrdinalIgnoreCase);

                if (sonuc == 0)
                    return orta;

                if (sonuc < 0)
                    sol = orta + 1;
                else
                    sag = orta - 1;
            }

            return -1;
        }

        private double MesafeHesapla(
            double enlem1,
            double boylam1,
            double enlem2,
            double boylam2)
        {
            const double dunyaYaricapi = 6371;

            double dEnlem = (enlem2 - enlem1) * Math.PI / 180;
            double dBoylam = (boylam2 - boylam1) * Math.PI / 180;

            double a =
                Math.Sin(dEnlem / 2) * Math.Sin(dEnlem / 2) +
                Math.Cos(enlem1 * Math.PI / 180) *
                Math.Cos(enlem2 * Math.PI / 180) *
                Math.Sin(dBoylam / 2) * Math.Sin(dBoylam / 2);

            double c = 2 * Math.Atan2(
                Math.Sqrt(a),
                Math.Sqrt(1 - a));

            return dunyaYaricapi * c;
        }

        private string CsvTemizle(string deger)
        {
            return "\"" + deger.Replace("\"", "\"\"") + "\"";
        }
    }

    public class AvlAgaci
    {
        private class Dugum
        {
            public string Deger;
            public int Yukseklik;
            public Dugum? Sol;
            public Dugum? Sag;

            public Dugum(string deger)
            {
                Deger = deger;
                Yukseklik = 1;
            }
        }

        private Dugum? kok;

        private int Yukseklik(Dugum? dugum)
        {
            return dugum?.Yukseklik ?? 0;
        }

        private int Denge(Dugum? dugum)
        {
            return dugum == null
                ? 0
                : Yukseklik(dugum.Sol) - Yukseklik(dugum.Sag);
        }

        private void YukseklikGuncelle(Dugum dugum)
        {
            dugum.Yukseklik =
                1 + Math.Max(Yukseklik(dugum.Sol), Yukseklik(dugum.Sag));
        }

        private Dugum SagaDondur(Dugum y)
        {
            Dugum x = y.Sol!;
            Dugum? t2 = x.Sag;

            x.Sag = y;
            y.Sol = t2;

            YukseklikGuncelle(y);
            YukseklikGuncelle(x);

            return x;
        }

        private Dugum SolaDondur(Dugum x)
        {
            Dugum y = x.Sag!;
            Dugum? t2 = y.Sol;

            y.Sol = x;
            x.Sag = t2;

            YukseklikGuncelle(x);
            YukseklikGuncelle(y);

            return y;
        }

        public void Ekle(string deger)
        {
            kok = EkleDugum(kok, deger);
        }

        private Dugum EkleDugum(Dugum? dugum, string deger)
        {
            if (dugum == null)
                return new Dugum(deger);

            int karsilastirma = string.Compare(
                deger,
                dugum.Deger,
                StringComparison.OrdinalIgnoreCase);

            if (karsilastirma < 0)
                dugum.Sol = EkleDugum(dugum.Sol, deger);
            else if (karsilastirma > 0)
                dugum.Sag = EkleDugum(dugum.Sag, deger);
            else
                return dugum;

            YukseklikGuncelle(dugum);

            int denge = Denge(dugum);

            if (denge > 1 && string.Compare(
                deger, dugum.Sol!.Deger,
                StringComparison.OrdinalIgnoreCase) < 0)
                return SagaDondur(dugum);

            if (denge < -1 && string.Compare(
                deger, dugum.Sag!.Deger,
                StringComparison.OrdinalIgnoreCase) > 0)
                return SolaDondur(dugum);

            if (denge > 1 && string.Compare(
                deger, dugum.Sol!.Deger,
                StringComparison.OrdinalIgnoreCase) > 0)
            {
                dugum.Sol = SolaDondur(dugum.Sol);
                return SagaDondur(dugum);
            }

            if (denge < -1 && string.Compare(
                deger, dugum.Sag!.Deger,
                StringComparison.OrdinalIgnoreCase) < 0)
            {
                dugum.Sag = SagaDondur(dugum.Sag);
                return SolaDondur(dugum);
            }

            return dugum;
        }

        public bool Ara(string deger)
        {
            Dugum? mevcut = kok;

            while (mevcut != null)
            {
                int sonuc = string.Compare(
                    deger,
                    mevcut.Deger,
                    StringComparison.OrdinalIgnoreCase);

                if (sonuc == 0)
                    return true;

                mevcut = sonuc < 0 ? mevcut.Sol : mevcut.Sag;
            }

            return false;
        }

        public List<string> KismiAra(string aranan)
        {
            var sonuclar = new List<string>();
            KismiAraGez(kok, aranan, sonuclar);
            return sonuclar;
        }

        private void KismiAraGez(Dugum? dugum, string aranan, List<string> sonuclar)
        {
            if (dugum == null)
                return;

            KismiAraGez(dugum.Sol, aranan, sonuclar);

            if (dugum.Deger.Contains(aranan, StringComparison.OrdinalIgnoreCase))
                sonuclar.Add(dugum.Deger);

            KismiAraGez(dugum.Sag, aranan, sonuclar);
        }

        public void Sil(string deger)
        {
            kok = SilDugum(kok, deger);
        }

        private Dugum? SilDugum(Dugum? dugum, string deger)
        {
            if (dugum == null)
                return null;

            int sonuc = string.Compare(
                deger,
                dugum.Deger,
                StringComparison.OrdinalIgnoreCase);

            if (sonuc < 0)
                dugum.Sol = SilDugum(dugum.Sol, deger);
            else if (sonuc > 0)
                dugum.Sag = SilDugum(dugum.Sag, deger);
            else
            {
                if (dugum.Sol == null)
                    return dugum.Sag;

                if (dugum.Sag == null)
                    return dugum.Sol;

                Dugum sonraki = dugum.Sag;

                while (sonraki.Sol != null)
                    sonraki = sonraki.Sol;

                dugum.Deger = sonraki.Deger;
                dugum.Sag = SilDugum(dugum.Sag, sonraki.Deger);
            }

            YukseklikGuncelle(dugum);

            int denge = Denge(dugum);

            if (denge > 1 && Denge(dugum.Sol) >= 0)
                return SagaDondur(dugum);

            if (denge > 1 && Denge(dugum.Sol) < 0)
            {
                dugum.Sol = SolaDondur(dugum.Sol!);
                return SagaDondur(dugum);
            }

            if (denge < -1 && Denge(dugum.Sag) <= 0)
                return SolaDondur(dugum);

            if (denge < -1 && Denge(dugum.Sag) > 0)
            {
                dugum.Sag = SagaDondur(dugum.Sag!);
                return SolaDondur(dugum);
            }

            return dugum;
        }
    }

    public class EczaneBilgi
    {
        public string Ad { get; set; } = "";
        public bool Nobetci { get; set; }
        public double Enlem { get; set; }
        public double Boylam { get; set; }
        public int YurumeyleDakika { get; set; }
        public int ArabaylaDakika { get; set; }
        public int TopluTasimaDakika { get; set; }
        public string Adres { get; set; } = "";
        public string YurumeTarifi { get; set; } = "";
        public string ArabaTarifi { get; set; } = "";
        public string TopluTasimaTarifi { get; set; } = "";

        public EczaneBilgi()
        {
        }

        public EczaneBilgi(
            string ad,
            bool nobetci,
            double enlem,
            double boylam,
            int yurumeyleDakika,
            int arabaylaDakika,
            int topluTasimaDakika,
            string adres = "",
            string yurumeTarifi = "",
            string arabaTarifi = "",
            string topluTasimaTarifi = "")
        {
            Ad = ad;
            Nobetci = nobetci;
            Enlem = enlem;
            Boylam = boylam;
            YurumeyleDakika = yurumeyleDakika;
            ArabaylaDakika = arabaylaDakika;
            TopluTasimaDakika = topluTasimaDakika;
            Adres = adres;
            YurumeTarifi = yurumeTarifi;
            ArabaTarifi = arabaTarifi;
            TopluTasimaTarifi = topluTasimaTarifi;
        }
    }

    public class IlacBilgi
    {
        public string Ilac { get; set; }
        public string Eczane { get; set; }
        public bool Stok { get; set; }

        public IlacBilgi(string ilac, string eczane, bool stok)
        {
            Ilac = ilac;
            Eczane = eczane;
            Stok = stok;
        }
    }

    public class EczaneHaritaBilgi
    {
        public string Ad { get; set; } = "";
        public bool Nobetci { get; set; }
        public double Enlem { get; set; }
        public double Boylam { get; set; }
        public int YurumeyleDakika { get; set; }
        public int ArabaylaDakika { get; set; }
        public int TopluTasimaDakika { get; set; }
        public string Adres { get; set; } = "";
        public string YurumeTarifi { get; set; } = "";
        public string ArabaTarifi { get; set; } = "";
        public string TopluTasimaTarifi { get; set; } = "";
    }
}