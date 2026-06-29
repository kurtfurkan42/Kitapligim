using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace Kitapligim // <-- Proje isminizle birebir eşitlendi
{
    public partial class MainWindow : Window
    {
        // Ekrandaki listeyi canlı olarak besleyecek koleksiyon
        public ObservableCollection<Kitap> KitapListesi { get; set; }
        // Listeden seçilen kitabı hafızada tutacak değişken
        private Kitap secilenKitap = null;

        private void lstKitaplar_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Eğer kullanıcı gerçekten bir kitap seçtiyse (Boşluğa tıklamadıysa)
            if (lstKitaplar.SelectedItem is Kitap kitap)
            {
                secilenKitap = kitap; // Seçilen kitabı hafızaya al

                // Bilgileri sol taraftaki kutulara doldur
                txtKitapAdi.Text = kitap.KitapAdi;
                txtYazar.Text = kitap.Yazar;
                dpBitirmeTarihi.SelectedDate = kitap.BitirmeTarihi;
                lblResimYolu.Text = string.IsNullOrEmpty(kitap.KapakResmiYolu) ? "Resim seçilmedi" : kitap.KapakResmiYolu;
            }
        }

        private void btnKitapSil_Click(object sender, RoutedEventArgs e)
        {
            if (secilenKitap == null)
            {
                MessageBox.Show("Lütfen silmek için önce sağ taraftaki listeden bir kitap seçin!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kullanıcıya emin olup olmadığını soralım
            var sonuc = MessageBox.Show($"'{secilenKitap.KitapAdi}' kitabını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (sonuc == MessageBoxResult.Yes)
            {
                // Kitabı listeden kaldır (ObservableCollection sayesinde ekrandan da anında silinir)
                KitapListesi.Remove(secilenKitap);

                // Form alanlarını temizle
                txtKitapAdi.Clear();
                txtYazar.Clear();
                dpBitirmeTarihi.SelectedDate = null;
                lblResimYolu.Text = "Resim seçilmedi";
                secilenKitap = null;

                // Güncel listeyi dosyaya kaydet
                VerileriKaydet();

                MessageBox.Show("Kitap silindi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnKitapGuncelle_Click(object sender, RoutedEventArgs e)
        {
            if (secilenKitap == null)
            {
                MessageBox.Show("Lütfen güncellemek için önce sağ taraftaki listeden bir kitap seçin!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Seçili kitabın özelliklerini formdaki yeni değerlerle değiştiriyoruz
            secilenKitap.KitapAdi = txtKitapAdi.Text;
            secilenKitap.Yazar = txtYazar.Text;
            secilenKitap.BitirmeTarihi = dpBitirmeTarihi.SelectedDate ?? DateTime.Now;
            secilenKitap.KapakResmiYolu = lblResimYolu.Text != "Resim seçilmedi" ? lblResimYolu.Text : "";

            // ListBox'ın görsel olarak yenilenmesini zorlamak için küçük bir hile yapıyoruz
            int index = KitapListesi.IndexOf(secilenKitap);
            KitapListesi[index] = secilenKitap;

            // Değişiklikleri dosyaya kaydet
            VerileriKaydet();
            // Seçimi ve formu temizle ki liste görseli tamamen tazelensin
            lstKitaplar.SelectedItem = null;
            txtKitapAdi.Clear();
            txtYazar.Clear();
            dpBitirmeTarihi.SelectedDate = null;
            lblResimYolu.Text = "Resim seçilmedi";
            secilenKitap = null;

            MessageBox.Show("Kitap başarıyla güncellendi!", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);


        }

        public MainWindow()
        {
            InitializeComponent();

            // Canlı listemizi oluşturup ekrana bağlıyoruz
            KitapListesi = new System.Collections.ObjectModel.ObservableCollection<Kitap>();
            lstKitaplar.ItemsSource = KitapListesi;

            // 1. ADIM: Önce bilgisayarda kaydedilmiş güncel bir dosya var mı diye bakıyoruz
            if (System.IO.File.Exists("kitaplar.json"))
            {
                try
                {
                    string jsonMetni = System.IO.File.ReadAllText("kitaplar.json");
                    var eskiKitaplar = System.Text.Json.JsonSerializer.Deserialize<System.Collections.Generic.List<Kitap>>(jsonMetni);

                    if (eskiKitaplar != null)
                    {
                        foreach (var kitap in eskiKitaplar)
                        {
                            KitapListesi.Add(kitap);
                        }
                    }
                }
                catch (Exception)
                {
                    // Dosya okumada bir hata olursa uygulamayı çökertme
                }
            }

            // 2. ADIM: Eğer dosya yoksa veya içi tamamen boşsa, senin verdiğin 43 kitabı ilk kez yükle
            if (KitapListesi.Count == 0)
            {
                HazirKitaplariYukle();
            }
        }

        // Görsel Seç butonuna tıklanınca çalışacak kodlar
        private void btnResimSec_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dosyaSecici = new OpenFileDialog();
            dosyaSecici.Filter = "Resim Dosyaları (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            if (dosyaSecici.ShowDialog() == true)
            {
                lblResimYolu.Text = dosyaSecici.FileName;
            }
        }

        // Kitap Ekle butonuna tıklanınca çalışacak kodlar
        private void btnKitapEkle_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKitapAdi.Text) || string.IsNullOrWhiteSpace(txtYazar.Text))
            {
                MessageBox.Show("Lütfen Kitap Adı ve Yazar alanlarını doldurun!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Kitap yeniKitap = new Kitap()
            {
                KitapAdi = txtKitapAdi.Text,
                Yazar = txtYazar.Text,
                BitirmeTarihi = dpBitirmeTarihi.SelectedDate ?? DateTime.Now,
                KapakResmiYolu = lblResimYolu.Text != "Resim seçilmedi" ? lblResimYolu.Text : ""
            };

            KitapListesi.Add(yeniKitap);

            // Giriş yapıldıktan sonra formu temizleme işlemleri
            txtKitapAdi.Clear();
            txtYazar.Clear();
            dpBitirmeTarihi.SelectedDate = null;
            lblResimYolu.Text = "Resim seçilmedi";

            // Kitabı listeye ekledikten sonra dosyaya da kaydet
            VerileriKaydet();
            MessageBox.Show("Kitap başarıyla eklendi!", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Listeyi bilgisayara JSON formatında kaydeden fonksiyon
        private void VerileriKaydet()
        {
            try
            {
                // Verileri anlaşılır ve düzenli bir metne dönüştürüyoruz
                string jsonMetni = System.Text.Json.JsonSerializer.Serialize(KitapListesi, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

                // Bu metni belgemizin yanına "kitaplar.json" adıyla kaydediyoruz
                System.IO.File.WriteAllText("kitaplar.json", jsonMetni);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler kaydedilirken bir hata oluştu: " + ex.Message);
            }
        }

        private void HazirKitaplariYukle()
        {
            // Eğer halihazırda kaydedilmiş bir dosyamız varsa veya liste doluysa çift kayıt yapmamak için durdur
            if (KitapListesi.Count > 0) return;

            // Tarihi olmayan kitaplar için varsayılan bir başlangıç tarihi belirliyoruz
            DateTime varsayilanTarih = new DateTime(2024, 1, 1);

            // 1 - 27: Tarihi belirtilmeyen kitaplar
            KitapListesi.Add(new Kitap { KitapAdi = "Haşlanmış Harikalar Diyarı ve Dünyanın Sonu", Yazar = "Haruki Murakami", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Psikanaliz ve Savaş Nevrozları", Yazar = "Sigmund Freud", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Zamanın Kısa Tarihi", Yazar = "Stephen Hawking", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "İFA 2: İlişkiler ve Stres", Yazar = "Sinan Canan", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Usher Evinin Çöküşü", Yazar = "Edgar Allan Poe", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Kral Oidipus", Yazar = "Sophokles", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Amak-ı Hayal", Yazar = "Şehbenderzade Filibeli Ahmed Hilmi", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Eros'un Istırabı", Yazar = "Byung-Chul Han", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Kadın Ruhu", Yazar = "Tolstoy", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Orlando", Yazar = "Virginia Woolf", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "İslam Öncesi Arap Mitolojisi", Yazar = "İbrahim Usta", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Kürk Mantolu Madonna", Yazar = "Sabahattin Ali", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Doğunun Limanları", Yazar = "Amin Maalouf", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Tavasin'enel Hak", Yazar = "Hallac-ı Mansur", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Yılanı Öldürseler", Yazar = "Yaşar Kemal", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Yürek Devleti", Yazar = "Mustafa İslamoğlu", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "İmrenilecek Bir Ölüm", Yazar = "Hüseyin Rahmi Gürpınar", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Allah'ın Ahlakiliği Sorunu", Yazar = "İlhami Güler", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Mutlu Olma Sanatı", Yazar = "Arthur Schopenhauer", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "The Lion, the Witch and the Wardrobe", Yazar = "Clive Staples Lewis", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Rahmanın Misafiri İnsan", Yazar = "Mehmet Kırkıncı", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Otomatik Portakal", Yazar = "Anthony Burgess", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "İşte Böyle Oldu", Yazar = "Natalia Ginzburg", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Siddhartha", Yazar = "Hermann Hesse", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Dr. Moreau'nun Adası", Yazar = "H. G. Wells", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Cthulhu'nun Çağrısı", Yazar = "Howard Phillips Lovecraft", BitirmeTarihi = varsayilanTarih });
            KitapListesi.Add(new Kitap { KitapAdi = "Percy Jackson: The Lightning Thief", Yazar = "Rick Riordan", BitirmeTarihi = varsayilanTarih });

            // 28 - 43: Tarihi belirli olan kitaplar
            KitapListesi.Add(new Kitap { KitapAdi = "Kırmızı Pazartesi", Yazar = "Gabriel García Márquez", BitirmeTarihi = new DateTime(2025, 1, 1) });
            KitapListesi.Add(new Kitap { KitapAdi = "Dune", Yazar = "Frank Herbert", BitirmeTarihi = new DateTime(2025, 1, 9) });
            KitapListesi.Add(new Kitap { KitapAdi = "Dune Mesihi", Yazar = "Frank Herbert", BitirmeTarihi = new DateTime(2025, 1, 13) });
            KitapListesi.Add(new Kitap { KitapAdi = "Kızıl Veba", Yazar = "Jack London", BitirmeTarihi = new DateTime(2025, 1, 13) });
            KitapListesi.Add(new Kitap { KitapAdi = "Dune Çocukları", Yazar = "Frank Herbert", BitirmeTarihi = new DateTime(2025, 1, 17) });
            KitapListesi.Add(new Kitap { KitapAdi = "Dune Tanrı İmparatoru", Yazar = "Frank Herbert", BitirmeTarihi = new DateTime(2025, 2, 6) });
            KitapListesi.Add(new Kitap { KitapAdi = "Yabancı", Yazar = "Albert Camus", BitirmeTarihi = new DateTime(2025, 2, 20) });
            KitapListesi.Add(new Kitap { KitapAdi = "Din Nedir", Yazar = "Ali Şeriati", BitirmeTarihi = new DateTime(2025, 3, 3) });
            KitapListesi.Add(new Kitap { KitapAdi = "Faust", Yazar = "Goethe", BitirmeTarihi = new DateTime(2025, 6, 16) });
            KitapListesi.Add(new Kitap { KitapAdi = "Tepedeki Ev", Yazar = "Shirley Jackson", BitirmeTarihi = new DateTime(2025, 7, 10) });
            KitapListesi.Add(new Kitap { KitapAdi = "Vejetaryen", Yazar = "Han Kang", BitirmeTarihi = new DateTime(2025, 9, 29) });
            KitapListesi.Add(new Kitap { KitapAdi = "Puslu Kıtalar Atlası", Yazar = "İhsan Oktay Anar", BitirmeTarihi = new DateTime(2025, 10, 3) });
            KitapListesi.Add(new Kitap { KitapAdi = "Sevdalinka", Yazar = "Ayşe Kulin", BitirmeTarihi = new DateTime(2025, 10, 27) });
            KitapListesi.Add(new Kitap { KitapAdi = "Ölü Ozanlar Derneği", Yazar = "N. H. Kleinbaum", BitirmeTarihi = new DateTime(2025, 11, 21) });
            KitapListesi.Add(new Kitap { KitapAdi = "Vakıf", Yazar = "Isaac Asimov", BitirmeTarihi = new DateTime(2025, 12, 15) });
            KitapListesi.Add(new Kitap { KitapAdi = "Beyaz Zambaklar Ülkesinde", Yazar = "Grigori Petrov", BitirmeTarihi = new DateTime(2026, 1, 16) });

            // Yüklenen bu 43 kitabı kalıcılaştırmak için yerel JSON dosyasına kaydet
            VerileriKaydet();
        }
    }
}