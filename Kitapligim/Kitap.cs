using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace Kitapligim
{
    public class Kitap
    {
        public string KitapAdi { get; set; } = string.Empty;
        public string Yazar { get; set; } = string.Empty;
        public DateTime BitirmeTarihi { get; set; }
        public string KapakResmiYolu { get; set; } = string.Empty;

        // --- BURAYI EKLEDİK: XAML bu özelliği okuyarak resmi ekrana çizecek ---
        // JsonIgnore eklemiyoruz çünkü System.Text.Json bunu get-only olduğu için zaten kaydetmeyecek
        [System.Text.Json.Serialization.JsonIgnore]
        public BitmapImage? KitapKapagi
        {
            get
            {
                // Eğer resim yolu boşsa veya dosya bilgisayarda yoksa boş dön (varsayılan boş kalır)
                if (string.IsNullOrEmpty(KapakResmiYolu) || !File.Exists(KapakResmiYolu))
                    return null;

                try
                {
                    // Resmi dosya yolundan güvenli bir şekilde belleğe yükleme şeması
                    BitmapImage bi = new BitmapImage();
                    bi.BeginInit();
                    bi.CacheOption = BitmapCacheOption.OnLoad; // Dosyayı kilitlemeden belleğe alur
                    bi.UriSource = new Uri(KapakResmiYolu);
                    bi.EndInit();
                    return bi;
                }
                catch
                {
                    return null; // Herhangi bir okuma hatasında uygulamayı çökertme
                }
            }
        }
    }
}